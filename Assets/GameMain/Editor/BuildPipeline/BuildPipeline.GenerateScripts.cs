using System.Collections.Generic;
using System.IO;
using GameMain.Utils;
using HybridCLR.Editor;
using UnityEditor;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static void Generate(string srcDir, string name, string password, List<string> fileList = null)
        {
            var dstFile = Path.Combine(Application.streamingAssetsPath, name).Replace('\\', '/');
            if (File.Exists(dstFile))
            {
                File.Delete(dstFile);
            }

            var srcFullDir = Path.GetFullPath(srcDir).Replace('\\', '/');
            if (!srcFullDir.EndsWith("/"))
            {
                srcFullDir += "/";
            }

            if (fileList == null || fileList.Count == 0)
            {
                var files = Directory.GetFiles(srcFullDir, "*", SearchOption.AllDirectories);
                fileList = new List<string>(files.Length);
                foreach (var file in files)
                {
                    if (file.EndsWith(".meta"))
                    {
                        continue;
                    }

                    var tmp = file.Replace('\\', '/').Replace(srcFullDir, "");
                    fileList.Add(tmp);
                }
            }

            if (fileList.Count == 0)
            {
                Debug.Log($"[BuildPipeline::GenerateScripts] {srcDir} filelist is empty!!! {name}");
                return;
            }

            using var ms = new MemoryStream();
            using var bw = new BinaryWriter(ms);
            bw.Write(fileList.Count);
            foreach (var file in fileList)
            {
                var filePath = $"{srcDir}/{file}";
                if (!File.Exists(filePath))
                {
                    Debug.Log($"[BuildPipeline::GenerateScripts]文件{filePath}不存在!");
                    continue;
                }

                bw.Write(file);
                var bytes = File.ReadAllBytes(filePath);
                bw.Write(bytes.Length);
                bw.Write(bytes);
            }

            using var output = new MemoryStream((int) ms.Length);
            if (!Utility.Compress(ms, output))
            {
                Debug.LogError($"[BuildPipeline::GenerateScripts] {name}失败？？？？");
                return;
            }

            var outBuffer = output.ToArray();
            outBuffer = XXTEA.Encrypt(outBuffer, password);
            PathUtility.EnsureExistFileDirectory(dstFile);
            File.WriteAllBytes(dstFile, outBuffer);
        }

        private static void GenerateScripts(BuildTarget target, bool compileDll = true)
        {
            var hotDllSrcDir = SettingsUtil.GetHotFixDllsOutputDirByTarget(target);
            if (compileDll)
            {
                CompileDll(hotDllSrcDir, target);
            }

            Generate(hotDllSrcDir, "hotfix.bytes", "hotfix", SettingsUtil.HotUpdateAssemblies);

            var aotDllDir = SettingsUtil.GetAssembliesPostIl2CppStripDir(target);
            Generate(aotDllDir, "base.bytes", "base", SettingsUtil.AOTMetaAssemblies);

            var luaDir = Path.Combine(Application.dataPath, "Res", "lua");
            Generate(luaDir, "lua.bytes", "lua");
        }

        [MenuItem("HybridCLR/GenerateScripts/ActiveBuildTarget")]
        private static void GenerateDllActiveBuildTarget()
        {
            GenerateScripts(EditorUserBuildSettings.activeBuildTarget);
        }

        [MenuItem("HybridCLR/GenerateScripts/Win64")]
        private static void GenerateDllWin64()
        {
            GenerateScripts(BuildTarget.StandaloneWindows64);
        }

        [MenuItem("HybridCLR/GenerateScripts/Android")]
        private static void GenerateDllAndroid()
        {
            GenerateScripts(BuildTarget.Android);
        }

        [MenuItem("HybridCLR/GenerateScripts/IOS")]
        private static void GenerateDllIos()
        {
            GenerateScripts(BuildTarget.iOS);
        }
    }
}
