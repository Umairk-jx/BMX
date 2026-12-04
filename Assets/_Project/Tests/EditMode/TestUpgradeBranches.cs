using BMX.Meta.Upgrades;
using UnityEditor;
using UnityEngine;

namespace BMX.Tests
{
    /// <summary>Creates in-memory Upgrade Branch assets for tests (destroy them with Object.DestroyImmediate).</summary>
    internal static class TestUpgradeBranches
    {
        internal static UpgradeBranchDefinition Create(UpgradeBranch branch, params (int cost, float delta)[] steps)
        {
            var definition = ScriptableObject.CreateInstance<UpgradeBranchDefinition>();
            var serialized = new SerializedObject(definition);
            serialized.FindProperty("_branch").enumValueIndex = (int)branch;
            serialized.FindProperty("_displayName").stringValue = branch.ToString();
            SerializedProperty array = serialized.FindProperty("_steps");
            array.arraySize = steps.Length;
            for (int i = 0; i < steps.Length; i++)
            {
                SerializedProperty step = array.GetArrayElementAtIndex(i);
                step.FindPropertyRelative("_cost").intValue = steps[i].cost;
                step.FindPropertyRelative("_statDelta").floatValue = steps[i].delta;
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            return definition;
        }
    }
}
