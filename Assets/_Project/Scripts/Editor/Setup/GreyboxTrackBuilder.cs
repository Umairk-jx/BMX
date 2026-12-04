using BMX.Editor.Track;
using BMX.Gameplay.Track;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Setup
{
    internal static class GreyboxTrackBuilder
    {
        private const float HalfWidth = 4f;
        private const float SampleStep = 2f;
        private const float PostSpacing = 20f;
        private const float PostOffset = 0.6f;
        private const string ProfileFolder = EditorAssetUtility.DataFolder + "/Track";
        private const string PostPrefabFolder = EditorAssetUtility.PrefabFolder + "/Track";
        private const string PostPrefabPath = PostPrefabFolder + "/EdgePost_Greybox.prefab";

        private static readonly float3[] Points =
        {
            new float3(0f, 0f, 0f), new float3(0f, 0f, 50f), new float3(0f, 0f, 100f),
            new float3(0f, 0f, 150f), new float3(15f, 1f, 200f), new float3(20f, 2f, 240f),
            new float3(20f, 2f, 290f), new float3(20f, 2f, 340f), new float3(5f, 0f, 380f),
            new float3(0f, 0f, 420f)
        };

        /// <summary>Legacy RideTest track: single TrackRoad mesh in Art/Greybox, primitive posts, no anchors. Unchanged by D19.</summary>
        public static TrackPath Create(Material road, Material post, Material ground, Material ramp)
        {
            TrackPath track = CreatePath(null, out SplineContainer container);
            Mesh mesh = BuildRoadMesh(container);
            EditorAssetUtility.SaveMesh(mesh, "TrackRoad", EditorAssetUtility.ArtFolder);
            CreateRoad(track.transform, mesh, road);
            CreatePosts(track.transform, container, post);
            CreateGround(mesh.bounds, ground, null);
            GreyboxRampBuilder.Create(track.transform, container, "Ramp_01", 110f, 4f, 1.2f, ramp, EditorAssetUtility.ArtFolder);
            GreyboxRampBuilder.Create(track.transform, container, "Ramp_02", 280f, 6f, 2f, ramp, EditorAssetUtility.ArtFolder);
            return track;
        }

        /// <summary>
        /// D19 new builds: same spline, road from TrackBuilder + Profile_Greybox baked to {bakeFolder}/{level}_Road_nn.asset, edge posts
        /// from the profile, anchored ramps. Profile and post prefab are created only if missing (D17).
        /// </summary>
        /// <param name="parent">Parent of the track and ground (the level prefab root).</param>
        /// <param name="meshFolder">Where the ramp wedge meshes are saved.</param>
        /// <param name="bakeFolder">Folder of the level prefab (road chunks go next to it, as TrackBuilder's Bake does).</param>
        /// <param name="level">Level prefab name, e.g. Level_RideTest.</param>
        public static TrackPath CreateWithBuilder(
            Material road, Material post, Material ground, Material ramp, Transform parent, string meshFolder, string bakeFolder, string level)
        {
            TrackPath track = CreatePath(parent, out SplineContainer container);
            TrackBuilder builder = track.gameObject.AddComponent<TrackBuilder>();
            var serialized = new SerializedObject(builder);
            serialized.FindProperty("_profile").objectReferenceValue = LoadOrCreateProfile(post);
            SerializedProperty materials = serialized.FindProperty("_materials");
            materials.arraySize = 1;
            materials.GetArrayElementAtIndex(0).objectReferenceValue = road;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            TrackBuilderTools.BakeTo(builder, bakeFolder, level);
            TrackBuilderTools.RefreshEdgeProps(builder);
            CreateGround(ChunkBounds(builder), ground, parent);

            GameObject ramp01 = GreyboxRampBuilder.Create(track.transform, container, "Ramp_01", 110f, 4f, 1.2f, ramp, meshFolder);
            GameObject ramp02 = GreyboxRampBuilder.Create(track.transform, container, "Ramp_02", 280f, 6f, 2f, ramp, meshFolder);
            TrackAnchorTools.Attach(ramp01, track, 110f, 0f, 0f, 0f);
            TrackAnchorTools.Attach(ramp02, track, 280f, 0f, 0f, 0f);
            return track;
        }

        private static TrackPath CreatePath(Transform parent, out SplineContainer container)
        {
            var root = new GameObject("Track");
            root.transform.SetParent(parent, false);
            container = root.AddComponent<SplineContainer>();
            container.Spline = CreateSpline();

            TrackPath track = root.AddComponent<TrackPath>();
            var serialized = new SerializedObject(track);
            serialized.FindProperty("_halfWidth").animationCurveValue = AnimationCurve.Constant(0f, 1f, HalfWidth);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return track;
        }

        /// <summary>Profile_Greybox: the default flat road (8 m UV) + edge posts every 20 m. Filled only when newly created (D17).</summary>
        private static TrackProfile LoadOrCreateProfile(Material post)
        {
            TrackProfile profile = EditorAssetUtility.LoadOrCreate<TrackProfile>(ProfileFolder, "Profile_Greybox", out bool created);
            if (!created) return profile;

            var serialized = new SerializedObject(profile);
            SerializedProperty props = serialized.FindProperty("_edgeProps");
            props.arraySize = 1;
            SerializedProperty prop = props.GetArrayElementAtIndex(0);
            prop.FindPropertyRelative("_prefab").objectReferenceValue = LoadOrCreatePostPrefab(post);
            prop.FindPropertyRelative("_spacing").floatValue = PostSpacing;
            prop.FindPropertyRelative("_side").enumValueIndex = (int)TrackSide.Both;
            prop.FindPropertyRelative("_offset").floatValue = PostOffset;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(profile);
            return profile;
        }

        /// <summary>Prefabs/Track/EdgePost_Greybox.prefab (pivot at the base), created only if missing.</summary>
        private static GameObject LoadOrCreatePostPrefab(Material material)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(PostPrefabPath);
            if (existing != null) return existing;

            var root = new GameObject("EdgePost_Greybox");
            var scale = new Vector3(0.3f, 1.2f, 0.3f);
            EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "Post", root.transform, new Vector3(0f, scale.y * 0.5f, 0f), scale, material);
            EditorAssetUtility.EnsureFolder(PostPrefabFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, PostPrefabPath);
            Object.DestroyImmediate(root);
            return asset;
        }

        private static Bounds ChunkBounds(TrackBuilder builder)
        {
            MeshFilter[] filters = builder.ChunkParent.GetComponentsInChildren<MeshFilter>();
            if (filters.Length == 0) return new Bounds(Vector3.zero, Vector3.one * 100f);

            Bounds bounds = filters[0].sharedMesh.bounds;
            for (int i = 1; i < filters.Length; i++) bounds.Encapsulate(filters[i].sharedMesh.bounds);
            return bounds;
        }

        private static Spline CreateSpline()
        {
            var spline = new Spline();
            for (int i = 0; i < Points.Length; i++) spline.Add(new BezierKnot(Points[i]), TangentMode.AutoSmooth);
            return spline;
        }

        private static Mesh BuildRoadMesh(SplineContainer container)
        {
            float length = container.CalculateLength();
            int segments = Mathf.CeilToInt(length / SampleStep);
            var vertices = new Vector3[(segments + 1) * 2];
            var uvs = new Vector2[vertices.Length];
            var triangles = new int[segments * 6];

            for (int i = 0; i <= segments; i++)
            {
                float t = (float)i / segments;
                GetFrame(container, t, out Vector3 position, out Vector3 right, out _);
                vertices[i * 2] = position - right * HalfWidth;
                vertices[i * 2 + 1] = position + right * HalfWidth;
                float v = t * length / (HalfWidth * 2f);
                uvs[i * 2] = new Vector2(0f, v);
                uvs[i * 2 + 1] = new Vector2(1f, v);
            }

            for (int i = 0; i < segments; i++) WriteQuad(triangles, i * 6, i * 2);

            var mesh = new Mesh { name = "TrackRoad", vertices = vertices, uv = uvs, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void WriteQuad(int[] triangles, int index, int vertex)
        {
            triangles[index] = vertex;
            triangles[index + 1] = vertex + 2;
            triangles[index + 2] = vertex + 1;
            triangles[index + 3] = vertex + 1;
            triangles[index + 4] = vertex + 2;
            triangles[index + 5] = vertex + 3;
        }

        internal static void GetFrame(SplineContainer container, float t, out Vector3 position, out Vector3 right, out Vector3 up)
        {
            container.Evaluate(t, out float3 p, out float3 tangent, out float3 upVector);
            Vector3 forward = math.normalizesafe(tangent, new float3(0f, 0f, 1f));
            up = math.normalizesafe(upVector, new float3(0f, 1f, 0f));
            right = Vector3.Cross(up, forward).normalized;
            position = p;
        }

        private static void CreateRoad(Transform parent, Mesh mesh, Material material)
        {
            var road = new GameObject("Road");
            road.transform.SetParent(parent, false);
            road.AddComponent<MeshFilter>().sharedMesh = mesh;
            road.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private static void CreatePosts(Transform parent, SplineContainer container, Material material)
        {
            var posts = new GameObject("EdgePosts").transform;
            posts.SetParent(parent, false);
            float length = container.CalculateLength();
            var scale = new Vector3(0.3f, 1.2f, 0.3f);

            for (float d = 0f; d <= length; d += PostSpacing)
            {
                GetFrame(container, d / length, out Vector3 position, out Vector3 right, out Vector3 up);
                Vector3 side = right * (HalfWidth + PostOffset);
                Vector3 lift = up * (scale.y * 0.5f);
                EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "PostL", posts, position - side + lift, scale, material);
                EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "PostR", posts, position + side + lift, scale, material);
            }
        }

        private static void CreateGround(Bounds roadBounds, Material material, Transform parent)
        {
            var position = new Vector3(roadBounds.center.x, roadBounds.min.y - 0.05f, roadBounds.center.z);
            var scale = new Vector3(roadBounds.size.x / 10f + 10f, 1f, roadBounds.size.z / 10f + 10f);
            EditorAssetUtility.CreatePrimitive(PrimitiveType.Plane, "Ground", parent, position, scale, material);
        }
    }
}
