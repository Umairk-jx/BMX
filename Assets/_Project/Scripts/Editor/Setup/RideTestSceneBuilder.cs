using BMX.Gameplay.Bikes;
using BMX.Gameplay.Cameras;
using BMX.Gameplay.Input;
using BMX.Gameplay.Knockout;
using BMX.Gameplay.Nitro;
using BMX.Gameplay.Race;
using BMX.Gameplay.Stunts;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Setup
{
    internal static class RideTestSceneBuilder
    {
        private const string BikePrefabFolder = EditorAssetUtility.PrefabFolder + "/Bikes";
        private const string BikeBasePath = BikePrefabFolder + "/Bike_Base.prefab";
        internal const string GreyboxModelPath = BikePrefabFolder + "/BikeModel_Greybox.prefab";
        private const float WheelRadius = 0.35f;
        private const float Wheelbase = 0.97f;
        /// <summary>ARCHITECTURE §7: ≈ 15° head angle, pointing up the fork (toward the rider).</summary>
        private static readonly Vector3 ForkAxis = new Vector3(0f, 0.96f, -0.27f).normalized;

        /// <summary>C1: RideTest.unity is retired; this builds Race.unity + Level_RideTest (create-if-missing, D17).</summary>
        [MenuItem("BMX/Setup/Create Ride Test Scene")]
        private static void Create() => RaceSceneBuilder.Create();

        internal static void CreateLight()
        {
            var go = new GameObject("Directional Light");
            go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            Light light = go.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
        }

        /// <summary>D17: logic-only bike (no model). Created once; an existing Bike_Base is never overwritten.</summary>
        internal static Bike LoadOrCreateBikeBase()
        {
            Bike existing = EditorAssetUtility.LoadPrefab<Bike>(BikeBasePath);
            if (existing != null) return existing;

            var root = new GameObject("Bike_Base");
            Rigidbody body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.8f, 0f);
            trigger.size = new Vector3(0.4f, 1.6f, 0.2f);
            Bike bike = root.AddComponent<Bike>();
            BikeVisuals visuals = root.AddComponent<BikeVisuals>();
            Transform modelRoot = new GameObject("ModelRoot").transform;
            modelRoot.SetParent(root.transform, false);

            var bikeSerialized = new SerializedObject(bike);
            bikeSerialized.FindProperty("_handling").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<BikeHandlingSettings>(EditorAssetUtility.DataFolder + "/Bikes", "BikeHandlingSettings_Default");
            bikeSerialized.ApplyModifiedPropertiesWithoutUndo();

            var visualsSerialized = new SerializedObject(visuals);
            visualsSerialized.FindProperty("_modelRoot").objectReferenceValue = modelRoot;
            visualsSerialized.ApplyModifiedPropertiesWithoutUndo();

            EditorAssetUtility.EnsureFolder(BikePrefabFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, BikeBasePath);
            Object.DestroyImmediate(root);
            return asset.GetComponent<Bike>();
        }

        /// <summary>D17: the only bike prefab a builder may regenerate. Overwriting in place keeps its GUID, so references survive.</summary>
        internal static BikeVisualRig CreateGreyboxModel()
        {
            var root = new GameObject("BikeModel_Greybox");
            BikeVisualRig rig = root.AddComponent<BikeVisualRig>();
            Transform lean = new GameObject("LeanPivot").transform;
            lean.SetParent(root.transform, false);
            var wheels = new Transform[2];
            Transform steer = BuildBikeVisual(lean, wheels, out Renderer riderRenderer, out Transform suspension);

            var serialized = new SerializedObject(rig);
            serialized.FindProperty("_leanPivot").objectReferenceValue = lean;
            serialized.FindProperty("_steerPivot").objectReferenceValue = steer;
            serialized.FindProperty("_suspensionPivot").objectReferenceValue = suspension;
            SerializedProperty spinPivots = serialized.FindProperty("_wheelSpinPivots");
            spinPivots.arraySize = wheels.Length;
            for (int i = 0; i < wheels.Length; i++) spinPivots.GetArrayElementAtIndex(i).objectReferenceValue = wheels[i];
            SerializedProperty riderRenderers = serialized.FindProperty("_riderRenderers");
            riderRenderers.arraySize = 1;
            riderRenderers.GetArrayElementAtIndex(0).objectReferenceValue = riderRenderer;
            serialized.FindProperty("_wheelRadius").floatValue = WheelRadius;
            serialized.FindProperty("_wheelbase").floatValue = Wheelbase;
            serialized.FindProperty("_forkAxis").vector3Value = ForkAxis;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorAssetUtility.EnsureFolder(BikePrefabFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(root, GreyboxModelPath);
            Object.DestroyImmediate(root);
            return asset.GetComponent<BikeVisualRig>();
        }

        private static Transform BuildBikeVisual(Transform parent, Transform[] wheels, out Renderer riderRenderer, out Transform suspension)
        {
            Material frame = EditorAssetUtility.LoadOrCreateMaterial("M_BikeFrame", new Color(0.85f, 0.1f, 0.1f));
            Material wheel = EditorAssetUtility.LoadOrCreateMaterial("M_Wheel", new Color(0.1f, 0.1f, 0.1f));
            Material rider = EditorAssetUtility.LoadOrCreateMaterial("M_Rider", new Color(0.2f, 0.45f, 0.9f));

            EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "Frame", parent, new Vector3(0f, 0.6f, 0f), new Vector3(0.12f, 0.12f, Wheelbase), frame);
            riderRenderer = EditorAssetUtility.CreatePrimitive(
                PrimitiveType.Capsule, "Rider", parent, new Vector3(0f, 1.35f, -0.1f), new Vector3(0.45f, 0.55f, 0.45f), rider).GetComponent<Renderer>();
            wheels[1] = CreateWheel("RearWheel", parent, -Wheelbase * 0.5f, wheel);

            Transform steer = new GameObject("SteerPivot").transform;
            steer.SetParent(parent, false);
            steer.localPosition = new Vector3(0f, 0f, Wheelbase * 0.5f);
            Vector3 axle = new Vector3(0f, WheelRadius, 0f);
            CreateForkTube("ForkUpper", steer, axle + ForkAxis * 0.48f, 0.36f, 0.06f, frame);
            EditorAssetUtility.CreatePrimitive(PrimitiveType.Cube, "Handlebar", steer, axle + ForkAxis * 0.68f, new Vector3(0.7f, 0.06f, 0.06f), frame);

            // Sprung part only: lower fork + front wheel slide along the fork axis; upper fork and bars stay on the steer pivot.
            suspension = new GameObject("SuspensionPivot").transform;
            suspension.SetParent(steer, false);
            CreateForkTube("ForkLower", suspension, axle + ForkAxis * 0.2f, 0.36f, 0.08f, frame);
            wheels[0] = CreateWheel("FrontWheel", suspension, 0f, wheel);
            return steer;
        }

        private static void CreateForkTube(string name, Transform parent, Vector3 centre, float length, float thickness, Material material)
        {
            GameObject tube = EditorAssetUtility.CreatePrimitive(
                PrimitiveType.Cube, name, parent, centre, new Vector3(thickness, length, thickness), material);
            tube.transform.localRotation = Quaternion.FromToRotation(Vector3.up, ForkAxis);
        }

        private static Transform CreateWheel(string name, Transform parent, float z, Material material)
        {
            Transform spin = new GameObject(name + "Spin").transform;
            spin.SetParent(parent, false);
            spin.localPosition = new Vector3(0f, WheelRadius, z);

            float diameter = WheelRadius * 2f;
            GameObject wheel = EditorAssetUtility.CreatePrimitive(
                PrimitiveType.Cylinder, name, spin, Vector3.zero, new Vector3(diameter, 0.04f, diameter), material);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            EditorAssetUtility.CreatePrimitive(
                PrimitiveType.Cube, name + "Spoke", spin, Vector3.zero, new Vector3(0.05f, diameter * 0.9f, 0.06f), material);
            return spin;
        }

        internal static RiderCameraController CreateCameras(
            out Camera worldCamera, out IntroCameraController introCamera, out FinishCameraController finishCamera)
        {
            var main = new GameObject("Main Camera") { tag = "MainCamera" };
            main.transform.SetPositionAndRotation(new Vector3(0f, 3.5f, -7f), Quaternion.Euler(12f, 0f, 0f));
            worldCamera = main.AddComponent<Camera>();
            worldCamera.farClipPlane = 1000f;
            main.AddComponent<AudioListener>();
            CinemachineBrain brain = main.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 1.2f);
            introCamera = CreateIntroCamera(main.transform, brain);
            finishCamera = CreateFinishCamera(main.transform, brain);

            var ride = new GameObject("CM_Ride");
            ride.transform.SetPositionAndRotation(main.transform.position, main.transform.rotation);
            CinemachineCamera cmCamera = ride.AddComponent<CinemachineCamera>();
            CinemachineFollow follow = ride.AddComponent<CinemachineFollow>();
            CinemachineRotationComposer composer = ride.AddComponent<CinemachineRotationComposer>();
            RiderCameraController controller = ride.AddComponent<RiderCameraController>();

            var serialized = new SerializedObject(controller);
            serialized.FindProperty("_camera").objectReferenceValue = cmCamera;
            serialized.FindProperty("_follow").objectReferenceValue = follow;
            serialized.FindProperty("_composer").objectReferenceValue = composer;
            serialized.FindProperty("_profile").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<CameraProfile>(EditorAssetUtility.DataFolder + "/Camera", "CameraProfile_Ride");

            var stunt = new GameObject("CM_Stunt");
            stunt.transform.SetPositionAndRotation(main.transform.position, main.transform.rotation);
            CinemachineCamera stuntCamera = stunt.AddComponent<CinemachineCamera>();
            stuntCamera.enabled = false;
            serialized.FindProperty("_stuntCamera").objectReferenceValue = stuntCamera;
            serialized.FindProperty("_stuntFollow").objectReferenceValue = stunt.AddComponent<CinemachineFollow>();
            serialized.FindProperty("_stuntComposer").objectReferenceValue = stunt.AddComponent<CinemachineRotationComposer>();
            serialized.FindProperty("_brain").objectReferenceValue = brain;
            serialized.FindProperty("_impulse").objectReferenceValue = ride.AddComponent<CinemachineImpulseSource>();
            ride.AddComponent<CinemachineImpulseListener>();
            stunt.AddComponent<CinemachineImpulseListener>();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return controller;
        }

        private static IntroCameraController CreateIntroCamera(Transform main, CinemachineBrain brain)
        {
            var go = new GameObject("CM_Intro");
            go.transform.SetPositionAndRotation(main.position, main.rotation);
            CinemachineCamera cmCamera = go.AddComponent<CinemachineCamera>();
            cmCamera.enabled = false;
            IntroCameraController controller = go.AddComponent<IntroCameraController>();

            var serialized = new SerializedObject(controller);
            serialized.FindProperty("_camera").objectReferenceValue = cmCamera;
            serialized.FindProperty("_brain").objectReferenceValue = brain;
            serialized.FindProperty("_profile").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<IntroCameraProfile>(EditorAssetUtility.DataFolder + "/Camera", "IntroCameraProfile_Default");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return controller;
        }

        private static FinishCameraController CreateFinishCamera(Transform main, CinemachineBrain brain)
        {
            var go = new GameObject("CM_Finish");
            go.transform.SetPositionAndRotation(main.position, main.rotation);
            CinemachineCamera cmCamera = go.AddComponent<CinemachineCamera>();
            cmCamera.enabled = false;
            FinishCameraController controller = go.AddComponent<FinishCameraController>();

            var serialized = new SerializedObject(controller);
            serialized.FindProperty("_camera").objectReferenceValue = cmCamera;
            serialized.FindProperty("_brain").objectReferenceValue = brain;
            serialized.FindProperty("_profile").objectReferenceValue =
                EditorAssetUtility.LoadOrCreate<FinishCameraProfile>(EditorAssetUtility.DataFolder + "/Camera", "FinishCameraProfile_Default");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return controller;
        }

        internal static RaceInstaller CreateInstaller(
            Bike bikePrefab, BikeVisualRig defaultBikeModel, RiderCameraController rideCamera, IntroCameraController introCamera,
            FinishCameraController finishCamera, LevelDefinition testLevel)
        {
            RaceInstaller installer = new GameObject("RaceInstaller").AddComponent<RaceInstaller>();
            var serialized = new SerializedObject(installer);
            serialized.FindProperty("_testLevel").objectReferenceValue = testLevel;
            serialized.FindProperty("_bikePrefab").objectReferenceValue = bikePrefab;
            serialized.FindProperty("_defaultBikeModel").objectReferenceValue = defaultBikeModel;
            serialized.FindProperty("_rideCamera").objectReferenceValue = rideCamera;
            serialized.FindProperty("_introCamera").objectReferenceValue = introCamera;
            serialized.FindProperty("_finishCamera").objectReferenceValue = finishCamera;
            serialized.FindProperty("_autoRestartDelay").floatValue = 0f;
            FillEmptyData(serialized);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return installer;
        }

        /// <summary>U1: puts the default data assets into every empty RaceInstaller data field (bike prefab + model, bike definition,
        /// nitro, stunts, input, race, knockout); assets are loaded or created only for an empty field. Caller applies. Returns fields filled.</summary>
        internal static int FillEmptyData(SerializedObject installer)
        {
            int filled = FillIfEmpty(installer, "_bikePrefab", LoadOrCreateBikeBase);
            filled += FillIfEmpty(installer, "_defaultBikeModel", LoadOrCreateGreyboxModel);
            filled += FillIfEmpty(installer, "_bikeDefinition", LoadBikeDefinition);
            filled += FillIfEmpty(installer, "_nitroSettings",
                () => EditorAssetUtility.LoadOrCreate<NitroSettings>(EditorAssetUtility.DataFolder + "/Nitro", "NitroSettings_Default"));
            filled += FillIfEmpty(installer, "_stuntSettings", LoadStuntSettings);
            filled += FillIfEmpty(installer, "_inputSettings",
                () => EditorAssetUtility.LoadOrCreate<TouchInputSettings>(EditorAssetUtility.DataFolder + "/Input", "TouchInputSettings_Default"));
            filled += FillIfEmpty(installer, "_raceSettings",
                () => EditorAssetUtility.LoadOrCreate<RaceSettings>(EditorAssetUtility.DataFolder + "/Race", "RaceSettings_Default"));
            filled += FillIfEmpty(installer, "_knockoutSettings",
                () => EditorAssetUtility.LoadOrCreate<KnockoutSettings>(EditorAssetUtility.DataFolder + "/Race", "KnockoutSettings_Default"));
            return filled;
        }

        private static int FillIfEmpty(SerializedObject target, string field, System.Func<Object> load)
        {
            SerializedProperty property = target.FindProperty(field);
            if (property == null || property.objectReferenceValue != null) return 0;

            property.objectReferenceValue = load();
            return property.objectReferenceValue != null ? 1 : 0;
        }

        private static BikeVisualRig LoadOrCreateGreyboxModel()
        {
            BikeVisualRig model = EditorAssetUtility.LoadPrefab<BikeVisualRig>(GreyboxModelPath);
            return model != null ? model : CreateGreyboxModel();
        }

        /// <summary>Creates StuntSettings_Default with Barspin + Flip the first time; never writes to an existing asset (D17).</summary>
        private static StuntSettings LoadStuntSettings()
        {
            string folder = EditorAssetUtility.DataFolder + "/Stunts";
            StuntSettings settings = EditorAssetUtility.LoadOrCreate<StuntSettings>(folder, "StuntSettings_Default", out bool created);
            if (!created) return settings;

            var serialized = new SerializedObject(settings);
            SerializedProperty stunts = serialized.FindProperty("_stunts");
            stunts.arraySize = 2;
            stunts.GetArrayElementAtIndex(0).objectReferenceValue =
                LoadStunt(folder, "Stunt_Barspin", StuntId.Barspin, 0.45f, 0.2f, 100, 5, StuntCameraMode.Impulse);
            stunts.GetArrayElementAtIndex(1).objectReferenceValue =
                LoadStunt(folder, "Stunt_Flip", StuntId.Flip, 0.55f, 0.2f, 200, 10, StuntCameraMode.StuntCamera);
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return settings;
        }

        private static StuntDefinition LoadStunt(
            string folder, string name, StuntId id, float duration, float recovery, int score, int coins, StuntCameraMode cameraMode)
        {
            StuntDefinition stunt = EditorAssetUtility.LoadOrCreate<StuntDefinition>(folder, name, out bool created);
            if (!created) return stunt;

            var serialized = new SerializedObject(stunt);
            serialized.FindProperty("_id").intValue = (int)id;
            serialized.FindProperty("_duration").floatValue = duration;
            serialized.FindProperty("_recovery").floatValue = recovery;
            serialized.FindProperty("_score").intValue = score;
            serialized.FindProperty("_coins").intValue = coins;
            serialized.FindProperty("_animTrigger").stringValue = id.ToString();
            serialized.FindProperty("_cameraMode").intValue = (int)cameraMode;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return stunt;
        }

        internal static BikeDefinition LoadBikeDefinition() =>
            EditorAssetUtility.LoadOrCreate<BikeDefinition>(EditorAssetUtility.DataFolder + "/Bikes", "BikeDefinition_Default");
    }
}
