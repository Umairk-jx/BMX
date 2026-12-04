using System;
using System.Reflection;
using BMX.Core.Audio;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace BMX.Editor.Setup
{
    /// <summary>
    /// G9 (D17: only what is missing): creates <see cref="MixerPath"/> with Music + SFX groups under Master and exposes their
    /// volumes as <see cref="MixerAudioVolumes.MusicVolumeParameter"/> / <see cref="MixerAudioVolumes.SfxVolumeParameter"/>.
    /// Unity has no public API for mixer groups, so this uses the editor's internal AudioMixerController by reflection and
    /// logs the manual steps if that API changed.
    /// </summary>
    internal static class AudioMixerBuilder
    {
        public const string MixerPath = "Assets/_Project/Audio/BMX_Mixer.mixer";

        private const string AudioFolder = "Assets/_Project/Audio";
        private const string ControllerTypeName = "UnityEditor.Audio.AudioMixerController";
        private const string GroupPathTypeName = "UnityEditor.Audio.AudioGroupParameterPath";
        private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        [MenuItem("BMX/Setup/Audio Mixer (Music + SFX)")]
        private static void Build()
        {
            AudioMixer mixer = EnsureMixer();
            if (mixer == null) return;

            Selection.activeObject = mixer;
            EditorGUIUtility.PingObject(mixer);
        }

        /// <summary>Loads or creates the mixer and adds whatever group or exposed parameter is missing. Null when creation failed.</summary>
        public static AudioMixer EnsureMixer()
        {
            AudioMixer mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>(MixerPath);
            try
            {
                if (mixer == null)
                {
                    EditorAssetUtility.EnsureFolder(AudioFolder);
                    mixer = (AudioMixer)Method(FindType(ControllerTypeName), "CreateMixerControllerAtPath").Invoke(null, new object[] { MixerPath });
                }

                EnsureGroup(mixer, "Music", MixerAudioVolumes.MusicVolumeParameter);
                EnsureGroup(mixer, "SFX", MixerAudioVolumes.SfxVolumeParameter);
            }
            catch (Exception e) when (e is MissingMemberException || e is TargetInvocationException || e is AmbiguousMatchException ||
                                      e is InvalidCastException || e is MissingMethodException)
            {
                Debug.LogError(
                    $"{nameof(AudioMixerBuilder)}: the internal mixer API changed ({e.Message}). Set it up by hand: Create → Audio Mixer at " +
                    $"'{MixerPath}', add groups Music and SFX under Master, right-click each Volume → Expose, and rename the exposed " +
                    $"parameters to '{MixerAudioVolumes.MusicVolumeParameter}' and '{MixerAudioVolumes.SfxVolumeParameter}'.");
                return mixer;
            }

            EditorUtility.SetDirty(mixer);
            AssetDatabase.SaveAssets();
            Debug.Log($"{nameof(AudioMixerBuilder)}: '{MixerPath}' has Music + SFX with exposed volumes.", mixer);
            return mixer;
        }

        private static void EnsureGroup(AudioMixer mixer, string name, string parameter)
        {
            Type controllerType = mixer.GetType();
            object group = FindGroup(mixer, name);
            if (group == null)
            {
                group = Method(controllerType, "CreateNewGroup").Invoke(mixer, new object[] { name, false });
                object master = Property(controllerType, "masterGroup").GetValue(mixer);
                Method(controllerType, "AddChildToParent").Invoke(mixer, new[] { group, master });
            }

            if (IsExposed(mixer, parameter)) return;

            object volumeGuid = Method(group.GetType(), "GetGUIDForVolume").Invoke(group, null);
            object path = Activator.CreateInstance(FindType(GroupPathTypeName), group, volumeGuid);
            Method(controllerType, "AddExposedParameter").Invoke(mixer, new[] { path });
            RenameExposed(mixer, volumeGuid, parameter);
        }

        private static AudioMixerGroup FindGroup(AudioMixer mixer, string name)
        {
            AudioMixerGroup[] groups = mixer.FindMatchingGroups(name);
            for (int i = 0; i < groups.Length; i++)
                if (groups[i].name == name) return groups[i];
            return null;
        }

        private static bool IsExposed(AudioMixer mixer, string parameter)
        {
            Array exposed = ExposedParameters(mixer);
            for (int i = 0; i < exposed.Length; i++)
            {
                object entry = exposed.GetValue(i);
                if ((string)Field(entry.GetType(), "name").GetValue(entry) == parameter) return true;
            }

            return false;
        }

        /// <summary>AddExposedParameter names it "MyExposedParam…"; the entry is a struct, so it is written back into the array.</summary>
        private static void RenameExposed(AudioMixer mixer, object guid, string parameter)
        {
            PropertyInfo property = Property(mixer.GetType(), "exposedParameters");
            Array exposed = ExposedParameters(mixer);
            for (int i = 0; i < exposed.Length; i++)
            {
                object entry = exposed.GetValue(i);
                Type entryType = entry.GetType();
                if (!Equals(Field(entryType, "guid").GetValue(entry), guid)) continue;

                Field(entryType, "name").SetValue(entry, parameter);
                exposed.SetValue(entry, i);
            }

            property.SetValue(mixer, exposed);
        }

        private static Array ExposedParameters(AudioMixer mixer) => (Array)Property(mixer.GetType(), "exposedParameters").GetValue(mixer);

        private static Type FindType(string fullName)
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type type = assembly.GetType(fullName);
                if (type != null) return type;
            }

            throw new MissingMemberException(fullName);
        }

        private static MethodInfo Method(Type type, string name) =>
            type.GetMethod(name, Members) ?? throw new MissingMemberException(type.FullName, name);

        private static PropertyInfo Property(Type type, string name) =>
            type.GetProperty(name, Members) ?? throw new MissingMemberException(type.FullName, name);

        private static FieldInfo Field(Type type, string name) =>
            type.GetField(name, Members) ?? throw new MissingMemberException(type.FullName, name);
    }
}
