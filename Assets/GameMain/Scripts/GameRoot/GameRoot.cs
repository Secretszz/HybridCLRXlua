using System.Collections;
using UnityEngine;

namespace GameMain.Scripts
{
    public partial class GameRoot : MonoBehaviour
    {
        public static GameRoot Instance = null;

        private IEnumerator Start()
        {
            Instance = this;

            Performance.Performance.Call(gameObject);
            yield return LoadGameDll();
            yield return RunDll();
        }
    }
}
