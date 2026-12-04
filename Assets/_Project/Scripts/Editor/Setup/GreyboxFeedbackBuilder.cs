using BMX.Gameplay.Pickups;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace BMX.Editor.Setup
{
    /// <summary>Creates the pickup burst particle prefab, the HUD coin icon prefab and the PickupFeedbackSettings asset.</summary>
    internal static class GreyboxFeedbackBuilder
    {
        private const string FxFolder = EditorAssetUtility.PrefabFolder + "/FX";
        private const string UiFolder = EditorAssetUtility.PrefabFolder + "/UI";
        private const string ParticleShader = "Universal Render Pipeline/Particles/Unlit";
        private const int UiLayer = 5;
        private static readonly Color Gold = new Color(1f, 0.82f, 0.15f);

        public static PickupFeedbackSettings CreateSettings()
        {
            PickupFeedbackSettings settings =
                EditorAssetUtility.LoadOrCreate<PickupFeedbackSettings>(EditorAssetUtility.DataFolder + "/Pickups", "PickupFeedbackSettings_Default");
            var serialized = new SerializedObject(settings);
            serialized.FindProperty("_burstPrefab").objectReferenceValue = CreateBurstPrefab();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            return settings;
        }

        public static RectTransform CreateCoinIconPrefab()
        {
            var go = new GameObject("CoinIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)) { layer = UiLayer };
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(64f, 64f);

            Image image = go.GetComponent<Image>();
            image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
            image.color = Gold;
            image.raycastTarget = false;

            EditorAssetUtility.EnsureFolder(UiFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(go, $"{UiFolder}/CoinIcon.prefab");
            Object.DestroyImmediate(go);
            return (RectTransform)asset.transform;
        }

        private static ParticleSystem CreateBurstPrefab()
        {
            var go = new GameObject("PickupBurst");
            ParticleSystem system = go.AddComponent<ParticleSystem>();
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = system.main;
            main.duration = 0.4f;
            main.loop = false;
            main.playOnAwake = true;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.6f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = new ParticleSystem.MinMaxGradient(Gold, Color.white);
            main.gravityModifier = 0.6f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 32;

            ParticleSystem.EmissionModule emission = system.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 18) });

            ParticleSystem.ShapeModule shape = system.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;

            ParticleSystem.SizeOverLifetimeModule size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            go.GetComponent<ParticleSystemRenderer>().sharedMaterial = LoadOrCreateParticleMaterial();

            EditorAssetUtility.EnsureFolder(FxFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(go, $"{FxFolder}/PickupBurst.prefab");
            Object.DestroyImmediate(go);
            return asset.GetComponent<ParticleSystem>();
        }

        private static Material LoadOrCreateParticleMaterial()
        {
            string path = $"{EditorAssetUtility.ArtFolder}/M_PickupBurst.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            EditorAssetUtility.EnsureFolder(EditorAssetUtility.ArtFolder);
            material = new Material(Shader.Find(ParticleShader)) { name = "M_PickupBurst" };
            AssetDatabase.CreateAsset(material, path);
            return material;
        }
    }
}
