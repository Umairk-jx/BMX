using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BMX.Editor.UI
{
    /// <summary>
    /// D22 "Collect Views": fills a scene object's empty component fields (Views, camera controllers…) with the single instance
    /// of that type in its scene. Fields already set, ambiguous types (several instances) and prefab / model references
    /// (field name contains "prefab" or "model") are left alone. Undo-aware.
    /// </summary>
    public static class SceneReferenceCollector
    {
        private static readonly string[] SkippedNameParts = { "prefab", "model" };

        public static ViewBindReport Collect(MonoBehaviour target)
        {
            var report = new ViewBindReport();
            Scene scene = target.gameObject.scene;
            if (!scene.IsValid() || PrefabUtility.IsPartOfPrefabAsset(target))
            {
                report.Notes.Add("Only works on objects in an open scene.");
                return report;
            }

            var serialized = new SerializedObject(target);
            GameObject[] roots = scene.GetRootGameObjects();
            List<FieldInfo> fields = SerializedFieldScanner.Fields(target.GetType(), IsComponentType);
            var found = new List<Component>();
            for (int i = 0; i < fields.Count; i++)
            {
                FieldInfo field = fields[i];
                if (IsSkippedName(field.Name)) continue;

                SerializedProperty property = serialized.FindProperty(field.Name);
                if (property == null || property.propertyType != SerializedPropertyType.ObjectReference) continue;
                if (property.objectReferenceValue != null)
                {
                    report.AlreadySet.Add(field.Name);
                    continue;
                }

                FindInScene(roots, field.FieldType, target, found);
                if (found.Count == 1)
                {
                    property.objectReferenceValue = found[0];
                    report.Bound.Add(field.Name);
                }
                else
                {
                    report.Missing.Add(found.Count == 0 ? field.Name : $"{field.Name} ({found.Count} candidates)");
                }
            }

            serialized.ApplyModifiedProperties();
            return report;
        }

        private static bool IsComponentType(Type type) => typeof(Component).IsAssignableFrom(type);

        private static bool IsSkippedName(string fieldName)
        {
            for (int i = 0; i < SkippedNameParts.Length; i++)
                if (fieldName.IndexOf(SkippedNameParts[i], StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        private static void FindInScene(GameObject[] roots, Type type, Component self, List<Component> found)
        {
            found.Clear();
            for (int i = 0; i < roots.Length; i++)
            {
                Component[] components = roots[i].GetComponentsInChildren(type, true);
                for (int j = 0; j < components.Length; j++)
                    if (components[j] != self) found.Add(components[j]);
            }
        }
    }
}
