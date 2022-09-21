using System;
using UnityEditor;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static string HybridClrBuildCacheDir => Application.dataPath + "/HybridCLRBuildCache";
        private static string AssetBundleOutputDir => $"{HybridClrBuildCacheDir}/AssetBundleOutput";
        private static string AssetBundleSourceDataTempDir => $"{HybridClrBuildCacheDir}/AssetBundleSourceData";

        private static string GetAssetBundleOutputDirByTarget(BuildTarget target)
        {
            return $"{AssetBundleOutputDir}/{target}";
        }

        private static string GetAssetBundleTempDirByTarget(BuildTarget target)
        {
            return $"{AssetBundleSourceDataTempDir}/{target}";
        }

        private static string ToRelativeAssetPath(string s)
        {
            return s.Substring(s.IndexOf("Assets/"));
        }

        /// <summary>
        /// 将HotFix.dll和HotUpdatePrefab.prefab打入common包.
        /// 将HotUpdateScene.unity打入scene包.
        /// </summary>
        /// <param name="target"></param>
        private static void BuildAssetBundleByTarget(BuildTarget target)
        {
            if (!CheckPlatform(target))
            {
                throw new Exception($"[BuildPipeline::CheckPlatform] 请先切到{target}平台再打包");
            }

            var tmpDir = GetAssetBundleTempDirByTarget(target);
            var outDir = GetAssetBundleOutputDirByTarget(target);
        }

        [MenuItem("HybridCLRxLua/AssetBundle/ActiveBuildTarget", false, 101)]
        private static void BuildSceneAssetBundleActiveBuildTarget()
        {
            BuildAssetBundleByTarget(EditorUserBuildSettings.activeBuildTarget);
        }

        [MenuItem("HybridCLRxLua/AssetBundle/Win64", false, 201)]
        private static void BuildSceneAssetBundleWin64()
        {
            BuildAssetBundleByTarget(BuildTarget.StandaloneWindows64);
        }

        [MenuItem("HybridCLRxLua/AssetBundle/Android", false, 202)]
        private static void BuildSceneAssetBundleAndroid()
        {
            BuildAssetBundleByTarget(BuildTarget.Android);
        }

        [MenuItem("HybridCLRxLua/AssetBundle/OSX", false, 203)]
        private static void BuildSceneAssetBundleMac()
        {
            BuildAssetBundleByTarget(BuildTarget.StandaloneOSX);
        }

        [MenuItem("HybridCLRxLua/AssetBundle/iOS", false, 204)]
        private static void BuildSceneAssetBundleIos()
        {
            BuildAssetBundleByTarget(BuildTarget.iOS);
        }
    }
}
