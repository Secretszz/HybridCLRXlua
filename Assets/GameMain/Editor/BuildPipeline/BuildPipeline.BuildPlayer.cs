using System.IO;
using HybridCLR.Editor;
using UnityEditor;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    { 
        private static bool CheckPlatform(BuildTarget target)
        {
            if (target != EditorUserBuildSettings.activeBuildTarget)
            {
                Debug.LogError($"请先切到W{target}平台再打包");
                return false;
            }

            return true;
        }

        [MenuItem("HybridCLR/Build/Win64")]
        public static void Build_Win64()
        {
            var target = BuildTarget.StandaloneWindows64;
            if (!CheckPlatform(target))
            {
                return;
            }

            Debug.Log("====> Build AssetBundle");
            BuildSceneAssetBundleActiveBuildTarget();

            var outputPath = $"{SettingsUtil.ProjectDir}/Release-Win64";
            var location = $"{outputPath}/HybridCLRXLua.exe";

            Debug.Log("====> Build App");

            var report = UnityEditor.BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] {"Assets/Scenes/GameMain.unity"},
                locationPathName = location,
                options = BuildOptions.None,
                target = target,
                targetGroup = BuildTargetGroup.Standalone,
            });
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                Debug.LogError("打包失败");
                return;
            }

#if UNITY_EDITOR
            Application.OpenURL($"file:///{location}");
#endif
        }

        [MenuItem("HybridCLR/Build/Android64")]
        public static void Build_Android64()
        {
            var target = BuildTarget.StandaloneWindows64;
            if (!CheckPlatform(target))
            {
                return;
            }

            var outputPath = $"{SettingsUtil.ProjectDir}/Release-Android";

            string location = outputPath + "/HybridCLRXLua.apk";

            var buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = new[] {"Assets/Scenes/GameMain.unity"},
                locationPathName = location,
                options = BuildOptions.None,
                target = target,
                targetGroup = BuildTargetGroup.Android,
            };

            Debug.Log("====> 第1次 Build App(为了生成补充AOT元数据dll)");
            UnityEditor.BuildPipeline.BuildPlayer(buildPlayerOptions);
            Debug.Log("====> Build AssetBundle");
            BuildSceneAssetBundleActiveBuildTarget();
            AssetDatabase.Refresh(ImportAssetOptions.ForceUpdate);

            Debug.Log("====> 第2次打包");
            UnityEditor.BuildPipeline.BuildPlayer(buildPlayerOptions);
#if UNITY_EDITOR
            Application.OpenURL($"file:///{outputPath}");
#endif
        }
    }
}
