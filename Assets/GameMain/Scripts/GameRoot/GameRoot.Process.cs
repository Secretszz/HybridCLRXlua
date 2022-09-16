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
        private AssetBundle _mAbDll = null;
        private System.Reflection.Assembly _gameDll = null;

        private IEnumerator LoadDllAssetBundle()
        {
            Debug.Log("[GameRoot] Start LoadDllAssetBundle");

            yield return LoadAssetBundle("dll", bundle => { _mAbDll = bundle; });

            var abTips = _mAbDll == null ? "null" : "not null";
            Debug.Log($"[GameRoot] LoadDllAssetBundle OK, AssetBundle is {abTips}");
        }

        private IEnumerator LoadGameDll()
        {
            Debug.Log("[GameRoot] Start LoadGameDll");
            if (_mAbDll == null)
            {
                Debug.Log($"[GameRoot] LoadGameDll AssetBundle is null");
                yield break;
            }

            var loadAssetAsync = _mAbDll.LoadAssetAsync<TextAsset>("Assembly-CSharp.dll");
            yield return loadAssetAsync;

            var ta = loadAssetAsync.asset as TextAsset;
            if (ta == null)
            {
                Debug.Log($"[GameRoot] LoadGameDll Asset is null");
                yield break;
            }

            if (ta.bytes == null || ta.bytes.Length == 0)
            {
                Debug.Log($"[GameRoot] LoadGameDll Asset is empty");
                yield break;
            }

            _gameDll = System.Reflection.Assembly.Load(ta.bytes);
            if (_gameDll == null)
            {
                Debug.Log($"[GameRoot] LoadGameDll Dll is null");
                yield break;
            }

            Debug.Log($"[GameRoot] LoadGameDll Dll success");
            yield return null;
        }

        private IEnumerator RunDll()
        {
            Debug.Log("[GameRoot] Start RunDll");

            if (_gameDll == null)
            {
                Debug.Log($"[GameRoot] RunDll Dll is null");
                yield break;
            }

            yield return null;

            var appType = _gameDll.GetType("HotFix.App");
            if (appType == null)
            {
                Debug.Log($"[GameRoot] RunDll appType is null");
                yield break;
            }

            yield return null;

            var mainMethod = appType.GetMethod("Main");
            if (mainMethod == null)
            {
                Debug.Log($"[GameRoot] RunDll Main is null");
                yield break;
            }

            mainMethod.Invoke(null, new object[] {_mAbDll});
        }
    }
}
