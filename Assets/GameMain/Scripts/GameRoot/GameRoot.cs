using System.Collections;
using UnityEngine;

namespace GameMain.Scripts
{
    public partial class GameRoot : MonoBehaviour
    {
        public static GameRoot Instance = null;
        
        private IEnumerator Start()
        {
            gameObject.AddComponent<ConsoleToSceen>();
            
            Instance = this;
            
            yield return LoadDllAssetBundle();
            yield return LoadGameDll();
            yield return RunDll();
        }
    }
}
