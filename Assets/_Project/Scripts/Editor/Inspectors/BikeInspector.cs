using BMX.Gameplay.Bikes;
using UnityEditor;
using UnityEngine;

namespace BMX.Editor.Inspectors
{
    [CustomEditor(typeof(Bike))]
    internal sealed class BikeInspector : UnityEditor.Editor
    {
        private const string ControlsHelp =
            "Editor controls:\n" +
            "W / Space (hold) — ride\n" +
            "A / D or ← / → — steer\n" +
            "↑ / ↓ — swipe up / down (stunts in air)\n" +
            "Mouse hold + drag in Game view / touch drag in Simulator & device — ride + steer";

        public override bool RequiresConstantRepaint() => Application.isPlaying;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(ControlsHelp, MessageType.Info);

            var bike = (Bike)target;
            if (!Application.isPlaying || !bike.IsInitialized) return;

            EditorGUILayout.LabelField("Runtime", EditorStyles.boldLabel);
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.FloatField("Speed (m/s)", bike.Speed);
                EditorGUILayout.FloatField("Distance (m)", bike.Distance);
                EditorGUILayout.FloatField("Lateral (m)", bike.Lateral);
                EditorGUILayout.Toggle("Grounded", bike.IsGrounded);
                EditorGUILayout.Toggle("Airborne", bike.IsAirborne);
                EditorGUILayout.Toggle("Crashed", bike.IsCrashed);
                EditorGUILayout.FloatField("Height (m)", bike.Height);
                EditorGUILayout.Slider("Nitro", bike.Nitro.Charge, 0f, bike.Nitro.Max);
                EditorGUILayout.Toggle("Nitro boosting", bike.Nitro.IsBoosting);
            }
        }
    }
}
