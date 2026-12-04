using BMX.Editor.UI;
using BMX.Gameplay.Race;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Inspectors
{
    [CustomEditor(typeof(RaceInstaller))]
    internal sealed class RaceInstallerInspector : UnityEditor.Editor
    {
        public override bool RequiresConstantRepaint() => Application.isPlaying;

        public override void OnInspectorGUI()
        {
            var installer = (RaceInstaller)target;
            DrawTestLevelError(installer.TestLevel);
            DrawDefaultInspector();
            if (!Application.isPlaying)
            {
                DrawCollectViews(installer);
                return;
            }

            if (installer.Session == null) return;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Runtime", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(true))
            {
                if (installer.Race != null)
                {
                    EditorGUILayout.EnumPopup("Phase", installer.Race.Phase);
                    EditorGUILayout.FloatField("Race time (s)", installer.Race.RaceTime);
                }

                if (installer.Race != null)
                    EditorGUILayout.TextField("Position", $"{installer.Positions.PositionOf(installer.PlayerBike)} / {installer.Positions.Count}");
                EditorGUILayout.IntField("Run coins", installer.Session.RunCoins);
                EditorGUILayout.IntField("Banked coins", installer.Session.BankedCoins);
                EditorGUILayout.IntField("Knockouts", installer.Session.Knockouts);
            }

            if (installer.Race == null) return;
            if (installer.Race.Phase == RacePhase.Intro && GUILayout.Button("Start race")) installer.Race.RequestStart();
            if (GUILayout.Button("Restart race")) installer.RestartRace();
        }

        /// <summary>D22: fills empty scene references (ride / intro / finish cameras) with the single instance in the scene.</summary>
        private void DrawCollectViews(RaceInstaller installer)
        {
            EditorGUILayout.Space();
            if (!GUILayout.Button("Collect Views")) return;

            SceneReferenceCollector.Collect(installer).Log($"Collect Views '{installer.name}'", installer);
            serializedObject.Update();
        }

        /// <summary>C1: the Test Level (with a level prefab) is required; the race does not start without it.</summary>
        private static void DrawTestLevelError(LevelDefinition testLevel)
        {
            if (testLevel == null)
                EditorGUILayout.HelpBox("Test Level is required: assign a LevelDefinition with a level prefab (e.g. Level_RideTest).", MessageType.Error);
            else if (testLevel.LevelPrefab == null)
                EditorGUILayout.HelpBox($"Test Level '{testLevel.name}' has no level prefab. The race will not start.", MessageType.Error);
        }
    }
}
