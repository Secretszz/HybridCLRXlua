using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using HybridCLR.Editor;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static void CopyFilesRecursively(string sourcePath, string targetPath)
        {
            try
            {
                //创建所有新目录
                foreach (var dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
                {
                    Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
                }

                //复制所有文件 & 保持文件名和路径一致
                foreach (var newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
                {
                    File.Copy(newPath, newPath.Replace(sourcePath, targetPath), true);
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        }

        //为非标准版本准备的，比如在Unity2020.3.3上编译，如果不使用相应版本的资源，就会导致编译失败（可能是xlua使用了比较复杂的用法）
        private static void CopyBuildToolsPath()
        {
            var src = Path.Combine(EditorApplication.applicationContentsPath, "il2cpp", "build");
            src = Path.GetFullPath(src).Replace('\\', '/');
            if (!Directory.Exists(src))
            {
                throw new Exception($"[BuildPipeline::] CopyBuildToolsPath {src} not Exists!!!");
            }

            var dst = Path.Combine(SettingsUtil.LocalIl2CppDir, "build");
            dst = Path.GetFullPath(dst).Replace('\\', '/');
            if (!Directory.Exists(dst))
            {
                throw new Exception($"[BuildPipeline::] CopyBuildToolsPath {dst} not Exists!!!");
            }
            else
            {
                Directory.Delete(dst, true);
            }

            CopyFilesRecursively(src, dst);
        }
    }
}
