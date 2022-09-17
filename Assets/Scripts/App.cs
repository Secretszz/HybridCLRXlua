using System;
using HybridCLR;
using System.Collections;
using System.Collections.Generic;
using GameMain.Scripts;
using HotFix.Utils;
using UnityEngine;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace HotFix
{
    public class App
    {
        private static unsafe void LoadMetadataForAotAssembly(Dictionary<string, byte[]> dllBytes)
        {
            dllBytes ??= new Dictionary<string, byte[]>();

            Debug.Log($"[App::LoadMetadataForAotAssembly] Count:{dllBytes.Count}");
            foreach (var dll in dllBytes)
            {
                Debug.Log($"[App::LoadMetadataForAotAssembly] load {dll.Key}");

                fixed (byte* ptr = dll.Value)
                {
                    var iPtr = (IntPtr) ptr;
                    var len = dll.Value.Length;
                    try
                    {
                        var err = (LoadImageErrorCode) RuntimeApi.LoadMetadataForAOTAssembly(iPtr, len);
                        if (err != LoadImageErrorCode.OK)
                        {
                            Debug.Log($"[App::LoadMetadataForAotAssembly] load {dll.Key} ret:{err}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.Log($"[App::LoadMetadataForAotAssembly] load {dll.Key} exception");
                        Debug.LogException(ex);
                    }
                }
            }

            Debug.Log($"[App::LoadMetadataForAotAssembly] finished!");
        }

        private static IEnumerator RunLua()
        {
            Debug.Log($"[App::RunLua]");
            LuaCache.Clear();
            yield return GameRoot.Instance.LoadData("base.bytes", "base", LoadMetadataForAotAssembly);
#if !UNITY_EDITOR
#endif

            LuaCache.Clear();
            Debug.Log($"[App::RunLua] LuaEnvUtil.Reset");
            if (LuaEnvUtil.Global == null)
            {
                LuaEnvUtil.Reset("", null);
            }

            yield return GameRoot.Instance.LoadData("lua.bytes", "lua", scripts =>
            {
                scripts ??= new Dictionary<string, byte[]>();
                foreach (var kv in scripts)
                {
                    LuaCache.Set(kv.Key, kv.Value);
                }
            });

            var code = LuaCache.Get("Launcher.lua.txt");
            if (code == null)
            {
                Debug.Log($"[App::RunLua] code is empty");
                yield break;
            }

            LuaEnvUtil.DoString(code);
        }

        public static void Main()
        {
            var go = new GameObject("HotFixMain");
            Object.DontDestroyOnLoad(go);

            Debug.Log("[App::Main] Run Main OK");

            GameRoot.Instance.StartCoroutine(RunLua());
        }
    }
}
