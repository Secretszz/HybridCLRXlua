using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace HotFix.Utils
{
    [XLua.BlackList]
    public static class LuaCache
    {
        private static readonly Dictionary<string, string> DictCustomCache = new Dictionary<string, string>(1024);

        public static bool ContainsKey(string strLuaName)
        {
            return DictCustomCache.ContainsKey(strLuaName);
        }

        public static string Get(string strLuaName)
        {
            if (DictCustomCache.TryGetValue(strLuaName, out var code) && !string.IsNullOrEmpty(code))
            {
                return code;
            }

            return "";
        }

        public static void Set(string strLuaName, string code)
        {
            if (DictCustomCache.ContainsKey(strLuaName))
            {
                Debug.Log($"[LuaCache::Set] {strLuaName} already exists!!!!");
            }

            DictCustomCache[strLuaName] = code;
        }

        public static void Clear()
        {
            DictCustomCache.Clear();
        }
    }
}
