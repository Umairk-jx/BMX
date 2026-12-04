using BMX.Editor.Track;
using BMX.Gameplay.Pickups;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Setup
{
    /// <summary>Creates Coin / NitroCell / Magnet / ScoreX2 prefabs + effect assets and a PickupSpawner (+ PickupAnimator) with a layout that avoids hazards and ramp landings.</summary>
    internal static class GreyboxPickupBuilder
    {
        private const string PickupPrefabFolder = EditorAssetUtility.PrefabFolder + "/Pickups";
        private const string EffectFolder = EditorAssetUtility.DataFolder + "/Pickups";
        private const float Coin = 0f;
        private const float NitroCell = 1f;
        private const float Magnet = 2f;
        private const float Multiplier = 3f;

        // kind, distance (m), lateral (m), count
        private static readonly float[,] Rows =
        {
            { Coin, 20f, 0f, 8f }, { Magnet, 58f, 2f, 1f }, { Coin, 64f, -2f, 6f }, { Multiplier, 134f, 0f, 1f },
            { Coin, 142f, 0f, 5f }, { NitroCell, 150f, 2.5f, 1f }, { Coin, 185f, -1.5f, 6f },
            { NitroCell, 240f, -2.5f, 1f }, { Magnet, 307f, 0f, 1f }, { Coin, 315f, 0f, 8f },
            { NitroCell, 342f, -2.5f, 1f }, { Coin, 356f, -1.5f, 6f }
        };

        /// <param name="anchorTrack">D19 builds: each row gets a PickupGroup_nn child with a TrackAnchor on this track; null = plain rows.</param>
        public static PickupSpawner Create(PickupFeedbackSettings feedback, TrackPath anchorTrack = null)
        {
            Pickup coin = BuildPrefab("Coin",
                EditorAssetUtility.LoadOrCreate<CoinEffect>(EffectFolder, "CoinEffect_1"),
                PrimitiveType.Cylinder, new Vector3(0.6f, 0.04f, 0.6f), new Vector3(90f, 0f, 0f),
                EditorAssetUtility.LoadOrCreateMaterial("M_Coin", new Color(1f, 0.8f, 0.1f)));
            Pickup nitro = BuildPrefab("NitroCell",
                EditorAssetUtility.LoadOrCreate<NitroEffect>(EffectFolder, "NitroEffect_25"),
                PrimitiveType.Capsule, new Vector3(0.35f, 0.35f, 0.35f), Vector3.zero,
                EditorAssetUtility.LoadOrCreateMaterial("M_NitroCell", new Color(0.2f, 0.4f, 1f)));
            Pickup magnet = BuildPrefab("Magnet",
                EditorAssetUtility.LoadOrCreate<MagnetEffect>(EffectFolder, "MagnetEffect_Default"),
                PrimitiveType.Cube, new Vector3(0.5f, 0.5f, 0.5f), new Vector3(45f, 0f, 45f),
                EditorAssetUtility.LoadOrCreateMaterial("M_Magnet", new Color(0.95f, 0.15f, 0.2f)));
            Pickup multiplier = BuildPrefab("ScoreX2",
                EditorAssetUtility.LoadOrCreate<ScoreMultiplierEffect>(EffectFolder, "ScoreMultiplierEffect_X2"),
                PrimitiveType.Sphere, new Vector3(0.55f, 0.55f, 0.55f), Vector3.zero,
                EditorAssetUtility.LoadOrCreateMaterial("M_ScoreX2", new Color(0.7f, 0.25f, 1f)));
            Pickup[] prefabs = { coin, nitro, magnet, multiplier };

            PickupSpawner spawner = new GameObject("Pickups").AddComponent<PickupSpawner>();
            var animator = new SerializedObject(spawner.GetComponent<PickupAnimator>());
            animator.FindProperty("_settings").objectReferenceValue = feedback;
            animator.ApplyModifiedPropertiesWithoutUndo();

            var serialized = new SerializedObject(spawner);
            SerializedProperty placements = serialized.FindProperty("_placements");
            placements.arraySize = Rows.GetLength(0);

            for (int i = 0; i < Rows.GetLength(0); i++)
            {
                SerializedProperty row = placements.GetArrayElementAtIndex(i);
                row.FindPropertyRelative("_prefab").objectReferenceValue = prefabs[(int)Rows[i, 0]];
                row.FindPropertyRelative("_distance").floatValue = Rows[i, 1];
                row.FindPropertyRelative("_lateral").floatValue = Rows[i, 2];
                row.FindPropertyRelative("_count").intValue = (int)Rows[i, 3];
                row.FindPropertyRelative("_spacing").floatValue = 3f;
                row.FindPropertyRelative("_height").floatValue = 0.8f;
                if (anchorTrack != null)
                    row.FindPropertyRelative("_anchor").objectReferenceValue = CreateGroupAnchor(spawner.transform, anchorTrack, i, Rows[i, 1], Rows[i, 2]);
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return spawner;
        }

        private static TrackAnchor CreateGroupAnchor(Transform parent, TrackPath track, int index, float distance, float lateral)
        {
            var group = new GameObject($"PickupGroup_{index:00}");
            group.transform.SetParent(parent, false);
            return TrackAnchorTools.Attach(group, track, distance, lateral, 0.8f, 0f);
        }

        private static Pickup BuildPrefab(
            string name, PickupEffect effect, PrimitiveType shape, Vector3 meshScale, Vector3 meshEuler, Material material)
        {
            var root = new GameObject(name);
            SphereCollider trigger = root.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.6f;

            Transform visual = new GameObject("Visual").transform;
            visual.SetParent(root.transform, false);
            GameObject mesh = EditorAssetUtility.CreatePrimitive(shape, "Mesh", visual, Vector3.zero, meshScale, material);
            mesh.transform.localRotation = Quaternion.Euler(meshEuler);

            Pickup pickup = root.AddComponent<Pickup>();
            var serialized = new SerializedObject(pickup);
            serialized.FindProperty("_effect").objectReferenceValue = effect;
            serialized.FindProperty("_visual").objectReferenceValue = visual;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorAssetUtility.EnsureFolder(PickupPrefabFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, $"{PickupPrefabFolder}/{name}.prefab");
            Object.DestroyImmediate(root);
            return asset.GetComponent<Pickup>();
        }
    }
}
