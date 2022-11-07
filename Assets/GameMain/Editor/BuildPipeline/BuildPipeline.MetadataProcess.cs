using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using GameMain.Utils;
using HybridCLR.Editor;
using UnityEditor;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static class Helper
        {
            public static void Reverse(IList<byte> src, IList<byte> dst)
            {
                var uLen = src.Count;
                for (var i = 0; i < uLen; ++i)
                {
                    dst[i] = src[uLen - i - 1];
                }
            }

            private static readonly int[] randstep = new int[] {1, 3, 5, 7, 5, 3, 1};

            public static void Xor(IList<byte> src, IList<byte> key)
            {
                var totalSize = src.Count;
                var uLen = key.Count;
                var randLen = randstep.Length;

                var i = 256;
                var randPos = 0;
                while (i < totalSize)
                {
                    src[i] ^= key[i % uLen];

                    randPos += randstep[randstep[i % randLen] % randLen];
                    if (randPos > totalSize)
                    {
                        randPos = 0;
                    }

                    i += randstep[randPos % randLen];
                }
            }
        }

        private static void OnEncryptMetadataProcess(string rootPath = null)
        {
            if (!_hybridClRxLuaSetting.EnabledEncryptGlobalMetadata)
            {
                SimpleLog.Log($"[BuildPipeline:EncryptMetadata] 未启用");
                return;
            }

            var srcPath = rootPath;
            if (string.IsNullOrEmpty(rootPath))
            {
                srcPath = $"{SettingsUtil.ProjectDir}/Temp/StagingArea/Data/Managed/Metadata/global-metadata.dat";
            }

            SimpleLog.Log($"[BuildPipeline:EncryptMetadata] {srcPath}");

            Encrypt(srcPath);
        }

        private static void Encrypt(string strFileName)
        {
            if (!File.Exists(strFileName))
            {
                throw new Exception($"[BuildPipeline::Encrypt] {strFileName}找不到!!!");
            }

            var sw = Stopwatch.StartNew();
            var fileBytes = File.ReadAllBytes(strFileName);

            var savePath = _hybridClRxLuaSetting.BackupOriginMetadataFilePath;
            if (!string.IsNullOrEmpty(savePath) && savePath.Length > 0)
            {
                if (Directory.Exists(savePath))
                {
                    var dateStr = DateTime.Now.ToString("yyyyMMddHHmm");
                    var dstFile = Path.Combine(savePath, $"global-metadata_{dateStr}.dat");
                    File.WriteAllBytes(dstFile, fileBytes);

                    SimpleLog.Log($"[BuildPipeline:Encrypt] back file to : {dstFile}");
                }
            }

            var header = new byte[256];
            Array.Copy(fileBytes, 0, header, 0, 256);

            var newHeader = new byte[256];
            Helper.Reverse(header, newHeader);

            var tmp = new List<byte>();
            tmp.AddRange(newHeader);
            tmp.AddRange(Encoding.UTF8.GetBytes(_hybridClRxLuaSetting.CustomGlobalMetadataPassword));

            newHeader = tmp.ToArray();

            Helper.Xor(fileBytes, newHeader);

            File.WriteAllBytes(strFileName, fileBytes);

            sw.Stop();

            SimpleLog.Log($"[BuildPipeline:Encrypt] finished: {sw.ElapsedMilliseconds} ms!!!");
        }

        private static void OnPrepareDecryptCode()
        {
            RevertMetadataLoaderCppFile();
            if (!_hybridClRxLuaSetting.EnabledEncryptGlobalMetadata)
            {
                SimpleLog.Log($"[BuildPipeline:OnPrepareDecryptCode] 未启用");
                return;
            }

            var strMetadataLoaderFile = "MetadataLoader2020.cpp";
#if !UNITY_2020_1_OR_NEWER
            strMetadataLoaderFile = "MetadataLoader2019.cpp";
#endif
            var assets = AssetDatabase.FindAssets(strMetadataLoaderFile);
            if (assets.Length == 0)
            {
                throw new Exception($"[BuildPipeline::OnPrepareDecryptCode] MetadataLoader.cpp找不到!!!");
            }

            var filePath = AssetDatabase.GUIDToAssetPath(assets[0]);
            var codeTemplate = AssetDatabase.LoadAssetAtPath<TextAsset>(filePath);
            if (codeTemplate == null || string.IsNullOrEmpty(codeTemplate.text))
            {
                throw new Exception($"[BuildPipeline::OnPrepareDecryptCode] codeTemplate is empty!!");
            }

            var codeTxt = codeTemplate.text;

            var src = Path.Combine(SettingsUtil.LocalIl2CppDir, "libil2cpp", "vm", "MetadataLoader.cpp");
            src = Path.GetFullPath(src).Replace('\\', '/');
            var tmpFile = src + ".DISABLED";
            if (!File.Exists(tmpFile))
            {
                File.Copy(src, tmpFile, true);
            }

            var password = Encoding.UTF8.GetBytes(_hybridClRxLuaSetting.CustomGlobalMetadataPassword);
            var passLen = password.Length;

            codeTxt = codeTxt.Replace("passwordLen = 0;", $"passwordLen = {passLen};");
            var paramsStr = new StringBuilder();
            for (var i = 0; i < passLen; ++i)
            {
                var tmp = "0";
                if (password[i] != 0)
                {
                    tmp = $"0x{password[i]:x}";
                }

                paramsStr.Append($"{tmp}{(i == passLen - 1 ? "" : ",")}");
            }

            codeTxt = codeTxt.Replace("unsigned char[passwordLen] {};",
                $"unsigned char[passwordLen] {{{paramsStr}}};");

            File.WriteAllText(src, codeTxt);
        }

        [MenuItem("HybridCLRxLua/Export/RevertMetadataLoaderCppFile", false, 201)]
        private static void RevertMetadataLoaderCppFile()
        {
            var src = Path.Combine(SettingsUtil.LocalIl2CppDir, "libil2cpp", "vm", "MetadataLoader.cpp");
            src = Path.GetFullPath(src).Replace('\\', '/');
            var tmpFile = src + ".DISABLED";

            if (File.Exists(tmpFile))
            {
                File.Copy(tmpFile, src, true);
                File.Delete(tmpFile);
                SimpleLog.Log($"[BuildPipeline:RevertMetadataLoaderCppFile] ok");
                return;
            }

            SimpleLog.Log($"[BuildPipeline:RevertMetadataLoaderCppFile] can't find src file!!!");
        }
    }
}
