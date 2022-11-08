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
        private class Helper
        {
            public byte[] Password;
            public ushort[] Table;

            public Helper(string password)
            {
                _setPassword(Encoding.UTF8.GetBytes(password));
            }

            private void _setPassword(byte[] password)
            {
                Password = password;
                if (Password == null || Password.Length == 0)
                {
                    Password = null;
                    Table = null;
                }
                else
                {
                    Table = new ushort[Password.Length];
                    var rand = new System.Random();
                    for (var i = 0; i < password.Length; ++i)
                    {
                        Table[i] = (ushort) rand.Next(ushort.MinValue + 64, ushort.MaxValue - 1);
                    }
                }
            }

            public void Xor(IList<byte> src)
            {
                var totalSize = src.Count;
                var keyLen = Password.Length;
                var startPos = 256;
                var randPos = 0;

                while (startPos < totalSize)
                {
                    src[startPos] ^= Password[randPos % keyLen];
                    startPos += Table[randPos % keyLen];
                    randPos++;
                }
            }
        }

        private static Helper _keyHelper;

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

            _keyHelper.Xor(fileBytes);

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

            _keyHelper = new Helper(_hybridClRxLuaSetting.CustomGlobalMetadataPassword);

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

            strMetadataLoaderFile = "MetadataLoaderHeader.cpp";
            assets = AssetDatabase.FindAssets(strMetadataLoaderFile);
            if (assets.Length == 0)
            {
                throw new Exception($"[BuildPipeline::OnPrepareDecryptCode] MetadataLoaderHeader.cpp找不到!!!");
            }

            filePath = AssetDatabase.GUIDToAssetPath(assets[0]);
            codeTemplate = AssetDatabase.LoadAssetAtPath<TextAsset>(filePath);
            if (codeTemplate == null || string.IsNullOrEmpty(codeTemplate.text))
            {
                throw new Exception($"[BuildPipeline::OnPrepareDecryptCode] MetadataLoaderHeader is empty!!");
            }

            var codeHeader = codeTemplate.text;

            var src = Path.Combine(SettingsUtil.LocalIl2CppDir, "libil2cpp", "vm", "MetadataLoader.cpp");
            src = Path.GetFullPath(src).Replace('\\', '/');
            var tmpFile = src + ".DISABLED";
            if (!File.Exists(tmpFile))
            {
                File.Copy(src, tmpFile, true);
            }

            var password = _keyHelper.Password;
            var passLen = password.Length;

            codeHeader = codeHeader.Replace("short keyLen = 0;", $"short keyLen = {passLen};");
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

            codeHeader = codeHeader.Replace("unsigned char Password[1]{};",
                $"unsigned char Password[{passLen}] {{{paramsStr}}};");

            paramsStr.Clear();
            var tableInfo = _keyHelper.Table;
            for (var i = 0; i < passLen; ++i)
            {
                var tmp = $"{tableInfo[i]}";
                paramsStr.Append($"{tmp}{(i == passLen - 1 ? "" : ",")}");
            }

            codeHeader = codeHeader.Replace("unsigned short Table[1]{};",
                $"unsigned short Table[{passLen}] {{{paramsStr}}};");

            codeTxt = codeTxt.Replace("//{{HEADER}}//", codeHeader);

            File.WriteAllText(src, codeTxt);
        }

        private static void RevertMetadataLoaderCppFile()
        {
            var src = Path.Combine(SettingsUtil.LocalIl2CppDir, "libil2cpp", "vm", "MetadataLoader.cpp");
            src = Path.GetFullPath(src).Replace('\\', '/');
            var tmpFile = src + ".DISABLED";

            if (File.Exists(tmpFile))
            {
                File.Copy(tmpFile, src, true);
                File.Delete(tmpFile);

                SimpleLog.Log($"[BuildPipeline:RevertMetadataLoaderCppFile] ok!!!");
            }
            else
            {
                SimpleLog.Log($"[BuildPipeline:RevertMetadataLoaderCppFile] can't find {tmpFile} file!!!");
            }
        }
    }
}
