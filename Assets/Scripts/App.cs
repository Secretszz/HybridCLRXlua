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
        private static unsafe void LoadMetadataForAotAssembly(AssetBundle dllAb)
        {
            Debug.Log($"[App] start LoadMetadataForAotAssembly");
            var aotDllList = new List<string>
            {
                "mscorlib.dll",
                "System.dll",
                "System.Core.dll",
            };

            foreach (var aotDllName in aotDllList)
            {
                Debug.Log($"[App] LoadMetadataForAotAssembly load {aotDllName}");
                var dllBytes = dllAb.LoadAsset<TextAsset>(aotDllName).bytes;
                fixed (byte* ptr = dllBytes)
                {
                    // 加载assembly对应的dll，会自动为它hook。一旦aot泛型函数的native函数不存在，用解释器版本代码
                    var err = (LoadImageErrorCode) RuntimeApi.LoadMetadataForAOTAssembly((IntPtr) ptr, dllBytes.Length);
                    if (err != LoadImageErrorCode.OK)
                    {
                        Debug.Log($"LoadMetadataForAotAssembly:{aotDllName}. ret:{err}");
                    }
                }

                Debug.Log($"[App] LoadMetadataForAotAssembly load {aotDllName} finished!");
            }
        }

        private static IEnumerator RunLua()
        {
            LuaCache.Clear();

            AssetBundle luaAb = null;
            yield return GameRoot.Instance.LoadAssetBundle("lua", ab => { luaAb = ab; });

            if (luaAb == null)
            {
                Debug.Log("[App] RunLua luaAb is null");
                yield break;
            }

            var loadAllAssetsAsync = luaAb.LoadAllAssetsAsync();
            yield return loadAllAssetsAsync;

            Action unloadAb = () =>
            {
                luaAb.Unload(true);
                luaAb = null;
            };

            var objs = loadAllAssetsAsync.allAssets;
            if (objs == null || objs.Length == 0)
            {
                unloadAb.Invoke();
                Debug.Log($"[App] RunLua Assets is empty");
                yield break;
            }

            foreach (var obj in objs)
            {
                var tmp = obj as TextAsset;
                if (tmp != null)
                {
                    LuaCache.Set(obj.name, tmp.text);
                }
            }

            unloadAb.Invoke();

            if (LuaEnvUtil.Global == null)
            {
                LuaEnvUtil.Reset("", null);
            }

            var code = LuaCache.Get("Launcher.lua");
            if (string.IsNullOrEmpty(code))
            {
                Debug.Log($"[App] RunLua code is empty");
                yield break;
            }

            LuaEnvUtil.DoString(code);
        }

        public static void Main(AssetBundle assetBundle)
        {
#if !UNITY_EDITOR
        LoadMetadataForAotAssembly(assetBundle);
#endif
            assetBundle.Unload(true);

            var go = new GameObject("HotFixMain");
            Object.DontDestroyOnLoad(go);

            Debug.Log("[App] Run Main OK");

            GameRoot.Instance.StartCoroutine(RunLua());
        }
    }
}
