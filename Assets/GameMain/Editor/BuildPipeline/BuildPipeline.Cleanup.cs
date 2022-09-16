using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static readonly List<string> LstLibCachePath = new List<string>
        {
            "il2cpp_android_arm64-v8a",
            "Il2cppBuildCache",
            "il2cpp_cache"
        };

        private static void Cleanup()
        {
            var libraryPath = Path.Combine(Application.dataPath, "..", "Library");
            if (Directory.Exists(libraryPath))
            {
                foreach (var cache in LstLibCachePath)
                {
                    var tmp = Path.GetFullPath(Path.Combine(libraryPath, cache)).Replace('\\', '/');
                    if (Directory.Exists(tmp))
                    {
                        Directory.Delete(tmp, true);
                        Debug.Log($"[BuildPipeline:Cleanup] delete {tmp}");
                    }
                }
            }
        }
    }
}
