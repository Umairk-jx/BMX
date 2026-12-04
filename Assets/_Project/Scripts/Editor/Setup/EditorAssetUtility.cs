using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Setup
{
    internal static class EditorAssetUtility
    {
        public const string ProjectRoot = "Assets/_Project";
        public const string ArtFolder = ProjectRoot + "/Art/Greybox";
        public const string DataFolder = ProjectRoot + "/Data";
        public const string SceneFolder = ProjectRoot + "/Scenes";
        public const string PrefabFolder = ProjectRoot + "/Prefabs";

        private const string LitShader = "Universal Render Pipeline/Lit";
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;

            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
        }

        public static T LoadOrCreate<T>(string folder, string name) where T : ScriptableObject => LoadOrCreate<T>(folder, name, out _);

        /// <param name="created">True only when the asset did not exist; callers may initialise it then, never otherwise (D17).</param>
        public static T LoadOrCreate<T>(string folder, string name, out bool created) where T : ScriptableObject
        {
            string path = $"{folder}/{name}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            created = asset == null;
            if (!created) return asset;

            EnsureFolder(folder);
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        /// <summary>Adds an enabled scene to the Build Profile scene list (shared list) unless it is already there.</summary>
        public static void AddSceneToBuildSettings(string scenePath)
        {
            EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
                if (scenes[i].path == scenePath) return;

            var list = new List<EditorBuildSettingsScene>(scenes) { new EditorBuildSettingsScene(scenePath, true) };
            EditorBuildSettings.scenes = list.ToArray();
        }

        /// <summary>Loads a prefab's component of type T, or null if the prefab does not exist.</summary>
        public static T LoadPrefab<T>(string path) where T : Component
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            return prefab != null ? prefab.GetComponent<T>() : null;
        }

        public static Material LoadOrCreateMaterial(string name, Color color)
        {
            string path = $"{ArtFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;

            EnsureFolder(ArtFolder);
            material = new Material(Shader.Find(LitShader)) { name = name };
            material.SetColor(BaseColorId, color);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        public static void SaveMesh(Mesh mesh, string name) => SaveMesh(mesh, name, ArtFolder);

        /// <summary>Saves (replacing) a generated mesh in <paramref name="folder"/>. Level prefabs use their own folder so
        /// rebuilding them never replaces meshes another scene references.</summary>
        public static void SaveMesh(Mesh mesh, string name, string folder)
        {
            string path = $"{folder}/{name}.asset";
            EnsureFolder(folder);
            if (AssetDatabase.LoadAssetAtPath<Mesh>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(mesh, path);
        }

        public static GameObject CreatePrimitive(
            PrimitiveType type, string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }
    }
}
