using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace OutwardBasicChatCommands.Utility.Helpers
{
    public static class ReflectionHelpers
    {
        private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        private static readonly Dictionary<string, FieldInfo> FieldCache = new();
        private static readonly Dictionary<string, PropertyInfo> PropertyCache = new();

        public static FieldInfo GetField(Type type, string name)
        {
            string key = type.FullName + "." + name;

            if (FieldCache.TryGetValue(key, out FieldInfo cached))
            {
                return cached;
            }

            FieldInfo field = type.GetField(name, InstanceMembers);
            FieldCache[key] = field;
            return field;
        }

        public static PropertyInfo GetProperty(Type type, string name)
        {
            string key = type.FullName + "." + name;

            if (PropertyCache.TryGetValue(key, out PropertyInfo cached))
            {
                return cached;
            }

            PropertyInfo property = type.GetProperty(name, InstanceMembers);
            PropertyCache[key] = property;
            return property;
        }

        public static float ReadFloat(object target, string fieldName)
        {
            if (target == null)
            {
                return 0f;
            }

            FieldInfo field = GetField(target.GetType(), fieldName);

            if (field == null || !(field.GetValue(target) is float value))
            {
                return 0f;
            }

            return value;
        }

        public static Vector2 ReadVector2(object target, string fieldName)
        {
            if (target == null)
            {
                return Vector2.zero;
            }

            FieldInfo field = GetField(target.GetType(), fieldName);

            if (field == null || !(field.GetValue(target) is Vector2 value))
            {
                return Vector2.zero;
            }

            return value;
        }

        public static Vector3 ReadVector3(object target, string fieldName)
        {
            if (target == null)
            {
                return Vector3.zero;
            }

            FieldInfo field = GetField(target.GetType(), fieldName);

            if (field == null || !(field.GetValue(target) is Vector3 value))
            {
                return Vector3.zero;
            }

            return value;
        }

        public static void WriteVector2(object target, string fieldName, Vector2 value)
        {
            if (target == null)
            {
                return;
            }

            FieldInfo field = GetField(target.GetType(), fieldName);
            field?.SetValue(target, value);
        }

        public static void WriteVector3(object target, string fieldName, Vector3 value)
        {
            if (target == null)
            {
                return;
            }

            FieldInfo field = GetField(target.GetType(), fieldName);
            field?.SetValue(target, value);
        }
    }
}