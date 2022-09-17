using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace GameMain.Scripts
{
    public partial class GameRoot
    {
        private System.Reflection.Assembly _gameDll = null;

        private IEnumerator LoadGameDll()
        {
            Debug.Log("[GameRoot::LoadGameDll] Start");
            yield return LoadData("hotfix.bytes", "hotfix", dict =>
            {
                if (dict == null)
                {
                    Debug.Log("[GameRoot::LoadGameDll] dict is null!");
                    return;
                }

                if (!dict.TryGetValue("Assembly-CSharp.dll", out var hotfixData))
                {
                    Debug.Log("[GameRoot::LoadGameDll] can't find Assembly-CSharp.dll!");
                    return;
                }

                if (hotfixData == null || hotfixData.Length == 0)
                {
                    Debug.Log("[GameRoot::LoadGameDll] can't find Assembly-CSharp.dll is empty");
                    return;
                }

                Debug.Log("[GameRoot::LoadGameDll] load Assembly-CSharp.dll ok!!!");

                _gameDll = System.Reflection.Assembly.Load(hotfixData);
                if (_gameDll == null)
                {
                    Debug.Log("[GameRoot::LoadGameDll] load Assembly-CSharp.dll failed");
                    return;
                }

                Debug.Log("[GameRoot::LoadGameDll] load Assembly-CSharp.dll success");
            });
        }

        private IEnumerator RunDll()
        {
            Debug.Log("[GameRoot::RunDll] Begin");

            if (_gameDll == null)
            {
                Debug.Log($"[GameRoot::RunDll] Dll is null");
                yield break;
            }

            yield return null;

            var appType = _gameDll.GetType("HotFix.App");
            if (appType == null)
            {
                Debug.Log($"[GameRoot::RunDll] appType is null");
                yield break;
            }

            yield return null;

            var mainMethod = appType.GetMethod("Main");
            if (mainMethod == null)
            {
                Debug.Log($"[GameRoot::RunDll] Main is null");
                yield break;
            }

            mainMethod.Invoke(null, null);
        }
    }
}
