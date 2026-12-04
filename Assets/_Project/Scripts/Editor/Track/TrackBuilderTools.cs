using System;
using System.Collections.Generic;
using System.IO;
using BMX.Editor.Setup;
using BMX.Gameplay.Track;
using Unity.Mathematics;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Splines;
using Object = UnityEngine.Object;

namespace BMX.Editor.Track
{
    /// <summary>
    /// D19 Editor operations for <see cref="TrackBuilder"/>: live rebuild into transient chunk meshes, auto-bank of spline knots,
    /// bake to Level_&lt;Name&gt;_Road_&lt;n&gt;.asset next to the level prefab, and edge-prop placement.
    /// Never writes TrackRoad, Art/ or another level's meshes.
    /// </summary>
    internal static class TrackBuilderTools
    {
        private const string ChunkParentName = "RoadChunks";
        private const string EdgePropsName = "EdgeProps";
        private const string ArtFolder = EditorAssetUtility.ProjectRoot + "/Art/";
        private const float BankSampleSpan = 5f;
        private const float BankTolerance = 0.05f;

        private static readonly TrackMeshGenerator Generator = new TrackMeshGenerator();
        private static readonly List<Mesh> Chunks = new List<Mesh>();
        private static readonly List<Mesh> PropScratch = new List<Mesh>();

        /// <summary>Regenerates the chunk objects with live (unsaved) meshes. False when the builder is not ready.</summary>
        public static bool Rebuild(TrackBuilder builder)
        {
            if (!IsReady(builder, out SplineContainer container)) return false;

            Transform parent = GetChunkParent(builder);
            CollectLiveMeshes(parent);
            Generator.Generate(container, builder.Profile, HalfWidthProvider(builder), Chunks);
            SyncChunks(builder, parent, container.transform);
            MarkDirty(builder);
            return true;
        }

        /// <summary>Rolls every knot into its corner (keeps knot positions and world tangents). True if a knot changed.</summary>
        public static bool ApplyAutoBank(TrackBuilder builder)
        {
            if (!builder.TryGetComponent(out SplineContainer container) || container.Spline == null) return false;

            Spline spline = container.Spline;
            float length = spline.GetLength();
            if (length <= 0f || spline.Count < 2) return false;

            bool changed = false;
            float dt = BankSampleSpan / length;
            for (int i = 0; i < spline.Count; i++)
            {
                float t = spline.CurveToSplineT(i);
                float t0 = math.saturate(t - dt);
                float t1 = math.saturate(t + dt);
                float turnRate = SignedTurn(spline.EvaluateTangent(t0), spline.EvaluateTangent(t1)) / Mathf.Max(0.01f, (t1 - t0) * length);
                float bank = Mathf.Clamp(-turnRate * builder.AutoBankFactor, -builder.AutoBankMaxAngle, builder.AutoBankMaxAngle);

                float3 forward = math.normalizesafe(spline.EvaluateTangent(t), math.forward());
                quaternion rotation = math.mul(quaternion.LookRotationSafe(forward, math.up()), quaternion.RotateZ(math.radians(bank)));
                BezierKnot knot = spline[i];
                if (Quaternion.Angle(knot.Rotation, rotation) < BankTolerance) continue;

                quaternion toLocal = math.inverse(rotation);
                knot.TangentIn = math.mul(toLocal, math.mul(knot.Rotation, knot.TangentIn));
                knot.TangentOut = math.mul(toLocal, math.mul(knot.Rotation, knot.TangentOut));
                knot.Rotation = rotation;
                spline.SetKnot(i, knot);
                changed = true;
            }

            return changed;
        }

        /// <summary>Rebuilds, then saves every chunk as Level_&lt;Name&gt;_Road_&lt;n&gt;.asset next to the level prefab
        /// (updates existing assets in place, deletes this level's surplus chunks) and assigns them.</summary>
        public static void Bake(TrackBuilder builder)
        {
            string prefabPath = LevelPrefabPath(builder);
            if (string.IsNullOrEmpty(prefabPath))
            {
                EditorUtility.DisplayDialog("Bake Track", "Bake needs the TrackBuilder inside a level prefab (open it in Prefab Mode).", "OK");
                return;
            }

            string folder = Path.GetDirectoryName(prefabPath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(folder) || IsUnderArt(folder))
            {
                EditorUtility.DisplayDialog("Bake Track", $"Level prefab '{prefabPath}' is under Art/; bake refused (D17).", "OK");
                return;
            }

            BakeTo(builder, folder, Path.GetFileNameWithoutExtension(prefabPath));
        }

        /// <summary>Rebuilds and saves the chunks as {folder}/{level}_Road_nn.asset (same names Bake uses, so a later Bake updates them in
        /// place). For setup builders that create a level before its prefab exists. False when not ready or the folder is under Art/.</summary>
        public static bool BakeTo(TrackBuilder builder, string folder, string level)
        {
            if (IsUnderArt(folder))
            {
                Debug.LogError($"Track bake into '{folder}' refused: never write to Art/ (D17).", builder);
                return false;
            }

            if (!Rebuild(builder)) return false;

            EditorAssetUtility.EnsureFolder(folder);

            Transform parent = GetChunkParent(builder);
            int count = parent.childCount;
            for (int i = 0; i < count; i++)
            {
                Transform chunk = parent.GetChild(i);
                chunk.TryGetComponent(out MeshFilter filter);
                Mesh live = filter.sharedMesh;
                string path = ChunkAssetPath(folder, level, i);
                Mesh asset = AssetDatabase.LoadAssetAtPath<Mesh>(path);
                if (asset == null)
                {
                    asset = Object.Instantiate(live);
                    AssetDatabase.CreateAsset(asset, path);
                }
                else
                {
                    EditorUtility.CopySerialized(live, asset);
                }

                asset.name = Path.GetFileNameWithoutExtension(path);
                filter.sharedMesh = asset;
                if (chunk.TryGetComponent(out MeshCollider collider)) collider.sharedMesh = asset;
                if (!EditorUtility.IsPersistent(live)) Object.DestroyImmediate(live);
            }

            for (int i = count; ; i++)
            {
                string stale = ChunkAssetPath(folder, level, i);
                if (AssetDatabase.LoadAssetAtPath<Mesh>(stale) == null) break;
                AssetDatabase.DeleteAsset(stale);
            }

            MarkDirty(builder);
            AssetDatabase.SaveAssets();
            return true;
        }

        private static bool IsUnderArt(string folder) => (folder + "/").StartsWith(ArtFolder, StringComparison.Ordinal);

        /// <summary>Replaces the EdgeProps children with the profile's edge props along both edges. Does not touch the road meshes.</summary>
        public static void RefreshEdgeProps(TrackBuilder builder)
        {
            if (!IsReady(builder, out SplineContainer container)) return;

            Func<float, float> halfWidthAt = HalfWidthProvider(builder);
            Generator.Generate(container, builder.Profile, halfWidthAt, PropScratch);
            for (int i = 0; i < PropScratch.Count; i++) PropScratch[i].hideFlags = HideFlags.HideAndDontSave;

            Transform root = GetOrCreateChild(builder.transform, EdgePropsName);
            for (int i = root.childCount - 1; i >= 0; i--) Undo.DestroyObjectImmediate(root.GetChild(i).gameObject);

            TrackEdgeProp[] props = builder.Profile.EdgeProps;
            Transform space = container.transform;
            for (int p = 0; p < props.Length; p++)
            {
                TrackEdgeProp prop = props[p];
                if (prop.Prefab == null) continue;

                for (float d = 0f; d <= Generator.Length; d += prop.Spacing)
                {
                    if (prop.Side != TrackSide.Right) PlaceProp(prop, root, space, d, -1f, halfWidthAt(d));
                    if (prop.Side != TrackSide.Left) PlaceProp(prop, root, space, d, 1f, halfWidthAt(d));
                }
            }

            MarkDirty(builder);
        }

        /// <summary>True when the chunks use baked mesh assets (no unbaked changes).</summary>
        public static bool IsBaked(TrackBuilder builder)
        {
            Transform parent = builder.ChunkParent != null ? builder.ChunkParent : builder.transform.Find(ChunkParentName);
            if (parent == null || parent.childCount == 0) return false;

            for (int i = 0; i < parent.childCount; i++)
            {
                if (!parent.GetChild(i).TryGetComponent(out MeshFilter filter)) return false;
                if (filter.sharedMesh == null || !EditorUtility.IsPersistent(filter.sharedMesh)) return false;
            }
            return true;
        }

        private static bool IsReady(TrackBuilder builder, out SplineContainer container)
        {
            container = null;
            if (builder == null || builder.Profile == null || builder.Profile.Segments.Length == 0) return false;
            if (!builder.TryGetComponent(out container) || container.Spline == null) return false;
            return container.Spline.Count >= 2;
        }

        private static Func<float, float> HalfWidthProvider(TrackBuilder builder)
        {
            if (!builder.TryGetComponent(out TrackPath track)) return builder.HalfWidthAt;

            track.EditorRefresh();
            return track.HalfWidthAt;
        }

        /// <summary>Reuses each chunk's live mesh; baked (asset) meshes are never written by a live rebuild.</summary>
        private static void CollectLiveMeshes(Transform parent)
        {
            Chunks.Clear();
            for (int i = 0; i < parent.childCount; i++)
            {
                Mesh mesh = parent.GetChild(i).TryGetComponent(out MeshFilter filter) ? filter.sharedMesh : null;
                Chunks.Add(mesh != null && !EditorUtility.IsPersistent(mesh) ? mesh : new Mesh());
            }
        }

        private static void SyncChunks(TrackBuilder builder, Transform parent, Transform space)
        {
            int submeshes = builder.Profile.SubmeshCount;
            var materials = new Material[submeshes];
            for (int i = 0; i < submeshes && i < builder.Materials.Length; i++) materials[i] = builder.Materials[i];
            bool collider = builder.GenerateCollider;

            for (int i = 0; i < Chunks.Count; i++)
            {
                Transform chunk = i < parent.childCount ? parent.GetChild(i) : CreateChunk(parent);
                chunk.name = $"Road_{i:00}";
                chunk.SetPositionAndRotation(space.position, space.rotation);
                chunk.localScale = Vector3.one;
                chunk.GetComponent<MeshFilter>().sharedMesh = Chunks[i];
                chunk.GetComponent<MeshRenderer>().sharedMaterials = materials;

                bool hasCollider = chunk.TryGetComponent(out MeshCollider meshCollider);
                if (collider && !hasCollider) meshCollider = chunk.gameObject.AddComponent<MeshCollider>();
                if (collider) meshCollider.sharedMesh = Chunks[i];
                else if (hasCollider) Object.DestroyImmediate(meshCollider);
            }

            for (int i = parent.childCount - 1; i >= Chunks.Count; i--)
            {
                GameObject surplus = parent.GetChild(i).gameObject;
                if (surplus.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null && !EditorUtility.IsPersistent(filter.sharedMesh))
                    Object.DestroyImmediate(filter.sharedMesh);
                Object.DestroyImmediate(surplus);
            }
        }

        private static Transform CreateChunk(Transform parent)
        {
            var go = new GameObject("Road", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            return go.transform;
        }

        private static Transform GetChunkParent(TrackBuilder builder)
        {
            if (builder.ChunkParent != null) return builder.ChunkParent;

            Transform parent = GetOrCreateChild(builder.transform, ChunkParentName);
            var serialized = new SerializedObject(builder);
            serialized.FindProperty("_chunkParent").objectReferenceValue = parent;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return parent;
        }

        private static Transform GetOrCreateChild(Transform owner, string name)
        {
            Transform child = owner.Find(name);
            if (child != null) return child;

            child = new GameObject(name).transform;
            child.SetParent(owner, false);
            return child;
        }

        private static void PlaceProp(TrackEdgeProp prop, Transform root, Transform space, float distance, float side, float halfWidth)
        {
            Generator.GetFrame(distance, out Vector3 position, out Vector3 forward, out Vector3 right, out Vector3 up);
            Vector3 local = position + right * (side * (halfWidth + prop.Offset));

            var instance = PrefabUtility.InstantiatePrefab(prop.Prefab, root) as GameObject;
            if (instance == null) instance = Object.Instantiate(prop.Prefab, root);
            instance.transform.SetPositionAndRotation(space.TransformPoint(local), space.rotation * Quaternion.LookRotation(forward, up));
            Undo.RegisterCreatedObjectUndo(instance, "Refresh Edge Props");
        }

        /// <summary>Signed heading change (deg) in the horizontal plane; positive = turning right.</summary>
        private static float SignedTurn(float3 from, float3 to)
        {
            var a = new Vector3(from.x, 0f, from.z);
            var b = new Vector3(to.x, 0f, to.z);
            if (a.sqrMagnitude < 1e-6f || b.sqrMagnitude < 1e-6f) return 0f;

            return Vector3.SignedAngle(a, b, Vector3.up);
        }

        private static string LevelPrefabPath(TrackBuilder builder)
        {
            PrefabStage stage = PrefabStageUtility.GetCurrentPrefabStage();
            if (stage != null && stage.scene == builder.gameObject.scene) return stage.assetPath;

            return PrefabUtility.IsPartOfPrefabInstance(builder.gameObject)
                ? PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(builder.gameObject)
                : null;
        }

        private static string ChunkAssetPath(string folder, string level, int index) => $"{folder}/{level}_Road_{index:00}.asset";

        private static void MarkDirty(TrackBuilder builder)
        {
            if (Application.isPlaying) return;

            EditorUtility.SetDirty(builder);
            EditorSceneManager.MarkSceneDirty(builder.gameObject.scene);
        }
    }
}
