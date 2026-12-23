using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Game.Editor.Ui
{
    /// <summary>
    /// Sets private [SerializeField] fields from Editor code, like dragging references in the Inspector.
    /// Throws when a field was renamed or a value doesn't fit, instead of leaving it empty silently.
    /// </summary>
    internal static class SerializedWiring
    {
        /// <summary>Sets an object reference.</summary>
        public static void Set(Object target, string field, Object value)
        {
            Edit(target, field, property => Assign(target, property, value));
        }

        /// <summary>Sets an array of object references.</summary>
        public static void Set(Object target, string field, Object[] values)
        {
            Edit(target, field, property =>
            {
                property.arraySize = values.Length;
                for (int i = 0; i < values.Length; i++)
                {
                    Assign(target, property.GetArrayElementAtIndex(i), values[i]);
                }
            });
        }

        /// <summary>Sets a color.</summary>
        public static void Set(Object target, string field, Color value)
        {
            Edit(target, field, property => property.colorValue = value);
        }

        /// <summary>Sets an array of colors.</summary>
        public static void Set(Object target, string field, Color[] values)
        {
            Edit(target, field, property =>
            {
                property.arraySize = values.Length;
                for (int i = 0; i < values.Length; i++)
                {
                    property.GetArrayElementAtIndex(i).colorValue = values[i];
                }
            });
        }

        /// <summary>Sets a bool.</summary>
        public static void Set(Object target, string field, bool value)
        {
            Edit(target, field, property => property.boolValue = value);
        }

        /// <summary>Sets a whole number, or an enum by its number.</summary>
        public static void Set(Object target, string field, int value)
        {
            Edit(target, field, property => property.intValue = value);
        }

        /// <summary>Sets a decimal number.</summary>
        public static void Set(Object target, string field, float value)
        {
            Edit(target, field, property => property.floatValue = value);
        }

        /// <summary>Sets a string.</summary>
        public static void Set(Object target, string field, string value)
        {
            Edit(target, field, property => property.stringValue = value);
        }

        /// <summary>Reads an object reference; throws when the field was renamed.</summary>
        public static T Get<T>(Object target, string field) where T : Object
        {
            using (var serialized = new SerializedObject(target))
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null)
                {
                    throw new InvalidOperationException($"{target.GetType().Name} has no serialized field '{field}'.");
                }

                return property.objectReferenceValue as T;
            }
        }

        private static void Edit(Object target, string field, Action<SerializedProperty> edit)
        {
            using (var serialized = new SerializedObject(target))
            {
                SerializedProperty property = serialized.FindProperty(field);
                if (property == null)
                {
                    throw new InvalidOperationException($"{target.GetType().Name} has no serialized field '{field}'.");
                }

                edit(property);
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void Assign(Object target, SerializedProperty property, Object value)
        {
            property.objectReferenceValue = value;

            // Unity turns a value of the wrong type into null without an error.
            if (value == null || property.objectReferenceValue != value)
            {
                throw new InvalidOperationException(
                    $"Can't assign '{value}' to {target.GetType().Name}.{property.propertyPath}.");
            }
        }
    }
}
