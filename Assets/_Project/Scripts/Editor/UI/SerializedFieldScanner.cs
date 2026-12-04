using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace BMX.Editor.UI
{
    /// <summary>Serialized instance fields of a MonoBehaviour type (public, or [SerializeField]), base classes included.</summary>
    internal static class SerializedFieldScanner
    {
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static List<FieldInfo> Fields(Type type, Func<Type, bool> fieldTypeFilter)
        {
            var result = new List<FieldInfo>();
            for (Type current = type; current != null && current != typeof(MonoBehaviour); current = current.BaseType)
            {
                FieldInfo[] fields = current.GetFields(Flags);
                for (int i = 0; i < fields.Length; i++)
                {
                    FieldInfo field = fields[i];
                    bool serialized = field.IsPublic ? !field.IsNotSerialized : field.IsDefined(typeof(SerializeField), true);
                    if (serialized && fieldTypeFilter(field.FieldType)) result.Add(field);
                }
            }

            return result;
        }
    }
}
