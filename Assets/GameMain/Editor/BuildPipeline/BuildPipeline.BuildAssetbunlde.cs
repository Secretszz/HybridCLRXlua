using System.Collections.Generic;
using System.IO;
using System.Linq;
using HybridCLR.Editor;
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
        /// <param name="tempDir"></param>
        /// <param name="outputDir"></param>
        /// <param name="target"></param>
        private static void BuildAssetBundles(string tempDir, string outputDir, BuildTarget target)
        {
            Directory.CreateDirectory(tempDir);
            Directory.CreateDirectory(outputDir);

            var abs = new List<AssetBundleBuild>();

            var abFiles = new List<string>();
            var hotfixDllSrcDir = SettingsUtil.GetHotFixDllsOutputDirByTarget(target);
            foreach (var dll in SettingsUtil.HotUpdateAssemblies)
            {
                var dllPath = $"{hotfixDllSrcDir}/{dll}";
                var dllBytesPath = $"{tempDir}/{dll}.bytes";
                File.Copy(dllPath, dllBytesPath, true);
                abFiles.Add(dllBytesPath);
                Debug.Log($"[BuildAssetBundles] copy hotfix dll {dllPath} -> {dllBytesPath}");
            }

            var aotDllDir = SettingsUtil.GetAssembliesPostIl2CppStripDir(target);
            foreach (var dll in SettingsUtil.AOTMetaAssemblies)
            {
                var dllPath = $"{aotDllDir}/{dll}";
                if (!File.Exists(dllPath))
                {
                    Debug.LogError(
                        $"ab中添加AOT补充元数据dll:{dllPath} 时发生错误,文件不存在。裁剪后的AOT dll在BuildPlayer时才能生成，因此需要你先构建一次游戏App后再打包。");
                    continue;
                }

                var dllBytesPath = $"{tempDir}/{dll}.bytes";
                File.Copy(dllPath, dllBytesPath, true);
                abFiles.Add(dllBytesPath);
                Debug.Log($"[BuildAssetBundles] copy AOT dll {dllPath} -> {dllBytesPath}");
            }

            abs.Add(new AssetBundleBuild
            {
                assetBundleName = "dll",
                assetNames = abFiles.Select(s => ToRelativeAssetPath(s)).ToArray(),
            });

            var luaFiles = Directory.GetFiles(Application.dataPath + "/Res/lua/", "*.txt", SearchOption.AllDirectories);
            if (luaFiles.Length > 0)
            {
                abs.Add(new AssetBundleBuild
                {
                    assetBundleName = "lua",
                    assetNames = luaFiles.Select(s => ToRelativeAssetPath(s)).ToArray(),
                });
            }

            UnityEditor.BuildPipeline.BuildAssetBundles(outputDir, abs.ToArray(),
                BuildAssetBundleOptions.DeterministicAssetBundle
                | BuildAssetBundleOptions.ChunkBasedCompression |
                BuildAssetBundleOptions.DisableLoadAssetByFileNameWithExtension, target);

            AssetDatabase.Refresh();

            var streamingAssetPathDst = $"{Application.streamingAssetsPath}";
            Directory.CreateDirectory(streamingAssetPathDst);

            foreach (var ab in abs)
            {
                var from = ToRelativeAssetPath($"{outputDir}/{ab.assetBundleName}");
                var to = ToRelativeAssetPath($"{streamingAssetPathDst}/{ab.assetBundleName}");

                Debug.Log($"copy to streamingassets:{from}-{to}");
                AssetDatabase.CopyAsset(from, to);
            }
        }

        private static void BuildAssetBundleByTarget(BuildTarget target)
        {
            CompileDllActiveBuildTarget();

            var tmpDir = GetAssetBundleTempDirByTarget(target);
            var outDir = GetAssetBundleOutputDirByTarget(target);
            BuildAssetBundles(tmpDir, outDir, target);
        }

        [MenuItem("HybridCLR/BuildBundles/ActiveBuildTarget")]
        public static void BuildSceneAssetBundleActiveBuildTarget()
        {
            BuildAssetBundleByTarget(EditorUserBuildSettings.activeBuildTarget);
        }

        [MenuItem("HybridCLR/BuildBundles/Win64")]
        private static void BuildSceneAssetBundleWin64()
        {
            BuildAssetBundleByTarget(BuildTarget.StandaloneWindows64);
        }

        [MenuItem("HybridCLR/BuildBundles/Android")]
        private static void BuildSceneAssetBundleAndroid()
        {
            BuildAssetBundleByTarget(BuildTarget.Android);
        }

        [MenuItem("HybridCLR/BuildBundles/IOS")]
        private static void BuildSceneAssetBundleIos()
        {
            BuildAssetBundleByTarget(BuildTarget.iOS);
        }
    }
}
