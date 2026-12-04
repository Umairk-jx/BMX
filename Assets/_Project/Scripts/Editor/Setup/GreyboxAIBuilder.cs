using BMX.Gameplay.AI;
using BMX.Gameplay.Bikes;
using BMX.Gameplay.Race;
using BMX.Gameplay.Track;
using UnityEditor;
using UnityEngine;
using UnityEngine.Splines;

namespace BMX.Editor.Setup
{
    /// <summary>Adds an AIRoute (3 lanes) to the track, creates Rookie / Pro / Ace AIProfiles and a LevelDefinition with all three.</summary>
    internal static class GreyboxAIBuilder
    {
        private const string ProfileFolder = EditorAssetUtility.DataFolder + "/AI";
        private const string LevelFolder = EditorAssetUtility.DataFolder + "/Levels";

        private static readonly (string Name, float Speed, float Corner, float Accuracy, float Gain, Color Tint)[] Profiles =
        {
            ("AIProfile_Rookie", 15.5f, 0.72f, 0.55f, 0.5f, new Color(0.2f, 0.8f, 0.3f)),
            ("AIProfile_Pro", 16.8f, 0.8f, 0.75f, 0.6f, new Color(1f, 0.55f, 0.1f)),
            ("AIProfile_Ace", 17.8f, 0.88f, 0.92f, 0.7f, new Color(0.6f, 0.25f, 0.9f))
        };

        /// <summary>Route whose racing line swings 2.2 m left around the major barrier (215 m, +2.5 m) so no lane crosses it.</summary>
        public static AIRoute CreateRoute(TrackPath track)
        {
            track.TryGetComponent(out SplineContainer container);
            float length = container.CalculateLength();
            AIRoute route = track.gameObject.AddComponent<AIRoute>();

            var line = new AnimationCurve(
                new Keyframe(0f, 0f), new Keyframe(190f / length, 0f), new Keyframe(205f / length, -2.2f),
                new Keyframe(228f / length, -2.2f), new Keyframe(243f / length, 0f), new Keyframe(1f, 0f));
            for (int i = 0; i < line.length; i++) line.SmoothTangents(i, 0f);

            var serialized = new SerializedObject(route);
            serialized.FindProperty("_racingLine").animationCurveValue = line;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return route;
        }

        public static LevelDefinition CreateLevel(BikeDefinition aiBike)
        {
            LevelDefinition level = EditorAssetUtility.LoadOrCreate<LevelDefinition>(LevelFolder, "Level_RideTest");
            var serialized = new SerializedObject(level);
            SerializedProperty racers = serialized.FindProperty("_aiRacers");
            racers.arraySize = Profiles.Length;

            for (int i = 0; i < Profiles.Length; i++)
            {
                SerializedProperty entry = racers.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("_profile").objectReferenceValue = CreateProfile(Profiles[i]);
                entry.FindPropertyRelative("_bike").objectReferenceValue = aiBike;
                entry.FindPropertyRelative("_tint").colorValue = Profiles[i].Tint;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(level);
            return level;
        }

        private static AIProfile CreateProfile((string Name, float Speed, float Corner, float Accuracy, float Gain, Color Tint) values)
        {
            AIProfile profile = EditorAssetUtility.LoadOrCreate<AIProfile>(ProfileFolder, values.Name);
            var serialized = new SerializedObject(profile);
            serialized.FindProperty("_baseSpeed").floatValue = values.Speed;
            serialized.FindProperty("_cornerSpeedFactor").floatValue = values.Corner;
            serialized.FindProperty("_accuracy").floatValue = values.Accuracy;
            serialized.FindProperty("_steerGain").floatValue = values.Gain;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(profile);
            return profile;
        }
    }
}
