using System;
using System.Collections;
using System.Collections.Generic;
using HybridCLR;
using UnityEngine;

namespace GameMain.Scripts
{
    public partial class GameRoot
    {
        private System.Reflection.Assembly _gameDll = null;

        private IEnumerator LoadGameDll()
        {
            GameMain.Utils.SimpleLog.Log("[GameRoot::LoadGameDll] Start");
            yield return ItorLoadData("hotfix.bytes", "hotfix", dict =>
            {
                if (dict == null)
                {
                    GameMain.Utils.SimpleLog.Log("[GameRoot::LoadGameDll] dict is null!");
                    return;
                }

                if (!dict.TryGetValue("Assembly-CSharp.dll", out var hotfixData))
                {
                    GameMain.Utils.SimpleLog.Log("[GameRoot::LoadGameDll] can't find Assembly-CSharp.dll!");
                    return;
                }

                if (hotfixData == null || hotfixData.Length == 0)
                {
                    GameMain.Utils.SimpleLog.Log("[GameRoot::LoadGameDll] can't find Assembly-CSharp.dll is empty");
                    return;
                }

                GameMain.Utils.SimpleLog.Log("[GameRoot::LoadGameDll] load Assembly-CSharp.dll ok!!!");

                _gameDll = System.Reflection.Assembly.Load(hotfixData);
                if (_gameDll == null)
                {
                    GameMain.Utils.SimpleLog.Log("[GameRoot::LoadGameDll] load Assembly-CSharp.dll failed");
                    return;
                }

                GameMain.Utils.SimpleLog.Log("[GameRoot::LoadGameDll] load Assembly-CSharp.dll success");
            });
        }

        private static void LoadMetadataForAotAssembly(Dictionary<string, byte[]> dllBytes)
        {
#if !UNITY_EDITOR
            dllBytes ??= new Dictionary<string, byte[]>();

            GameMain.Utils.SimpleLog.Log($"[App::LoadMetadataForAotAssembly] Count:{dllBytes.Count}");
            foreach (var dll in dllBytes)
            {
                GameMain.Utils.SimpleLog.Log($"[App::LoadMetadataForAotAssembly] load {dll.Key}");

                try
                {
                    var err = RuntimeApi.LoadMetadataForAOTAssembly(dll.Value, HomologousImageMode.SuperSet);
                    if (err != LoadImageErrorCode.OK)
                    {
                        GameMain.Utils.SimpleLog.Log($"[App::LoadMetadataForAotAssembly] load {dll.Key} ret:{err}");
                    }
                }
                catch (Exception ex)
                {
                    GameMain.Utils.SimpleLog.Log($"[App::LoadMetadataForAotAssembly] load {dll.Key} exception");
                    GameMain.Utils.SimpleLog.LogException(ex);
                }
            }

            GameMain.Utils.SimpleLog.Log($"[App::LoadMetadataForAotAssembly] finished!");
#endif
        }

        private IEnumerator RunDll()
        {
            GameMain.Utils.SimpleLog.Log("[GameRoot::RunDll] Begin");

#if !UNITY_EDITOR
            GameMain.Utils.SimpleLog.Log("[GameRoot::RunDll] LoadMetadataForAotAssembly");
            yield return  ItorLoadData("base.bytes", "base", res =>
            {
                res ??= new Dictionary<string, byte[]>();
                LoadMetadataForAotAssembly(res);
            });
            GameMain.Utils.SimpleLog.Log("[GameRoot::RunDll] LoadMetadataForAotAssembly Finished");
#endif

            if (_gameDll == null)
            {
                GameMain.Utils.SimpleLog.Log($"[GameRoot::RunDll] Dll is null");
                yield break;
            }

            yield return null;

            var appType = _gameDll.GetType("HotFix.App");
            if (appType == null)
            {
                GameMain.Utils.SimpleLog.Log($"[GameRoot::RunDll] appType is null");
                yield break;
            }

            yield return null;

            var mainMethod = appType.GetMethod("Main");
            if (mainMethod == null)
            {
                GameMain.Utils.SimpleLog.Log($"[GameRoot::RunDll] Main is null");
                yield break;
            }

            mainMethod.Invoke(null, null);
        }
    }
}
