using System;
using System.Reflection;
using UnityEngine;

namespace FacilityUIFix
{
    /// <summary>极简私有字段读取工具（prefab 中的 [SerializeField] private 引用）。</summary>
    internal static class Refl
    {
        public static T Field<T>(object target, string name) where T : class
        {
            if (target == null) return null;
            var t = target.GetType();
            while (t != null)
            {
                var f = t.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
                if (f != null)
                {
                    try { return f.GetValue(target) as T; }
                    catch { return null; }
                }
                t = t.BaseType;
            }
            return null;
        }
    }
}
