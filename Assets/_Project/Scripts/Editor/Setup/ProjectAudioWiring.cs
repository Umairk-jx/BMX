using BMX.App.Boot;
using BMX.Core.Audio;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// G9/D28: points the scenes at BMX_Mixer — GameRoot._audioMixer in Boot.unity and every SfxPlayer._output in Race.unity
    /// (the mixer's SFX group). Fills empty fields only (D17); scenes without a change are not saved.
    /// </summary>
    internal static class ProjectAudioWiring
    {
        private const string BootPath = EditorAssetUtility.SceneFolder + "/Boot.unity";
        private const string RacePath = EditorAssetUtility.SceneFolder + "/Race.unity";
        private const string SfxGroupName = "SFX";

        internal static void Apply(AudioMixer mixer)
        {
            if (mixer == null)
            {
                Debug.LogWarning($"{nameof(ProjectAudioWiring)}: no mixer; GameRoot and SfxPlayer audio routing left unchanged.");
                return;
            }

            FillEmpty<GameRoot>(BootPath, "_audioMixer", mixer);

            AudioMixerGroup sfx = FindGroup(mixer, SfxGroupName);
            if (sfx != null) FillEmpty<SfxPlayer>(RacePath, "_output", sfx);
            else Debug.LogWarning($"{nameof(ProjectAudioWiring)}: '{mixer.name}' has no '{SfxGroupName}' group; SfxPlayer output left unchanged.", mixer);
        }

        private static void FillEmpty<T>(string scenePath, string field, Object value) where T : Component
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null) return;

            Scene scene = SceneManager.GetSceneByPath(scenePath);
            bool opened = !scene.isLoaded;
            if (opened) scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);

            int filled = 0;
            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                T[] components = roots[i].GetComponentsInChildren<T>(true);
                for (int c = 0; c < components.Length; c++)
                {
                    var serialized = new SerializedObject(components[c]);
                    SerializedProperty property = serialized.FindProperty(field);
                    if (property == null || property.objectReferenceValue != null) continue;

                    property.objectReferenceValue = value;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                    filled++;
                }
            }

            if (filled > 0)
            {
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"{nameof(ProjectAudioWiring)}: set {typeof(T).Name}.{field} on {filled} object(s) in '{scenePath}'.");
            }

            if (opened) EditorSceneManager.CloseScene(scene, true);
        }

        private static AudioMixerGroup FindGroup(AudioMixer mixer, string name)
        {
            AudioMixerGroup[] groups = mixer.FindMatchingGroups(name);
            for (int i = 0; i < groups.Length; i++)
                if (groups[i].name == name) return groups[i];
            return null;
        }
    }
}
