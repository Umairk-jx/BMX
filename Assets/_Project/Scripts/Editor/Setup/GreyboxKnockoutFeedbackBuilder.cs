using System.IO;
using BMX.UI.Popups;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Setup
{
    /// <summary>Creates the knockout popup prefab, a synthesized greybox knockout SFX (.wav) and the KnockoutFeedbackSettings asset.</summary>
    internal static class GreyboxKnockoutFeedbackBuilder
    {
        private const string UiFolder = EditorAssetUtility.PrefabFolder + "/UI";
        private const string AudioFolder = EditorAssetUtility.ProjectRoot + "/Audio";
        private const string ClipPath = AudioFolder + "/SFX_Knockout.wav";
        private const int UiLayer = 5;
        private const int SampleRate = 44100;
        private const float ClipLength = 0.45f;

        public static KnockoutFeedbackSettings CreateSettings()
        {
            KnockoutFeedbackSettings settings =
                EditorAssetUtility.LoadOrCreate<KnockoutFeedbackSettings>(EditorAssetUtility.DataFolder + "/UI", "KnockoutFeedbackSettings_Default");
            var serialized = new SerializedObject(settings);
            SerializedProperty sfx = serialized.FindProperty("_sfx");
            if (sfx.objectReferenceValue == null) sfx.objectReferenceValue = LoadOrCreateClip();
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            return settings;
        }

        public static TMP_Text CreatePopupPrefab()
        {
            var go = new GameObject("KnockoutPopup", typeof(RectTransform), typeof(CanvasRenderer)) { layer = UiLayer };
            var rect = (RectTransform)go.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(700f, 260f);

            TextMeshProUGUI text = go.AddComponent<TextMeshProUGUI>();
            if (TMP_Settings.defaultFontAsset != null) text.font = TMP_Settings.defaultFontAsset;
            text.text = "KNOCKOUT!";
            text.fontSize = 110f;
            text.fontStyle = FontStyles.Bold;
            text.color = new Color(1f, 0.35f, 0.2f);
            text.alignment = TextAlignmentOptions.Center;
            text.raycastTarget = false;

            EditorAssetUtility.EnsureFolder(UiFolder);
            GameObject asset = PrefabUtility.SaveAsPrefabAsset(go, $"{UiFolder}/KnockoutPopup.prefab");
            Object.DestroyImmediate(go);
            return asset.GetComponent<TMP_Text>();
        }

        private static AudioClip LoadOrCreateClip()
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(ClipPath);
            if (clip != null) return clip;

            EditorAssetUtility.EnsureFolder(AudioFolder);
            File.WriteAllBytes(ClipPath, EncodeWav(SynthesizeKnockout()));
            AssetDatabase.ImportAsset(ClipPath);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(ClipPath);
        }

        /// <summary>Falling-pitch thump + noise crack + a short bright "ding" for the coin reward.</summary>
        private static float[] SynthesizeKnockout()
        {
            var samples = new float[Mathf.CeilToInt(SampleRate * ClipLength)];
            var random = new System.Random(7);
            const float DingStart = 0.08f;
            float phase = 0f;

            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / SampleRate;
                phase += 2f * Mathf.PI * Mathf.Lerp(180f, 45f, Mathf.Clamp01(t / 0.25f)) / SampleRate;
                float thump = Mathf.Sin(phase) * Mathf.Exp(-t * 9f) * 0.8f;
                float noise = ((float)random.NextDouble() * 2f - 1f) * Mathf.Exp(-t * 35f) * 0.6f;
                float dingTime = t - DingStart;
                float ding = dingTime > 0f ? Mathf.Sin(2f * Mathf.PI * 1320f * dingTime) * Mathf.Exp(-dingTime * 10f) * 0.25f : 0f;
                samples[i] = Mathf.Clamp(thump + noise + ding, -1f, 1f);
            }

            return samples;
        }

        /// <summary>16-bit PCM mono WAV.</summary>
        private static byte[] EncodeWav(float[] samples)
        {
            const int BytesPerSample = 2;
            int dataSize = samples.Length * BytesPerSample;

            using var stream = new MemoryStream(44 + dataSize);
            using var writer = new BinaryWriter(stream);
            writer.Write(new[] { 'R', 'I', 'F', 'F' });
            writer.Write(36 + dataSize);
            writer.Write(new[] { 'W', 'A', 'V', 'E', 'f', 'm', 't', ' ' });
            writer.Write(16);
            writer.Write((short)1);
            writer.Write((short)1);
            writer.Write(SampleRate);
            writer.Write(SampleRate * BytesPerSample);
            writer.Write((short)BytesPerSample);
            writer.Write((short)16);
            writer.Write(new[] { 'd', 'a', 't', 'a' });
            writer.Write(dataSize);
            for (int i = 0; i < samples.Length; i++) writer.Write((short)(samples[i] * short.MaxValue));

            writer.Flush();
            return stream.ToArray();
        }
    }
}
