using System;
using System.Collections.Generic;
using System.IO;
using GameMain.Editor.BuildPipeline.BuildPipelineCore;
using HybridCLR.Editor;
using HybridCLR.Editor.LinkGenerator;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Il2Cpp;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static readonly List<string> LstCustomFiles = new List<string>
        {
            "hotfix.bytes",
            "base.bytes",
            "lua.bytes"
        };

        private static void ProcessStreamingData(BuildTarget target, string rootPath = null)
        {
            GenerateScripts(target, false);

            var srcPath = string.IsNullOrEmpty(rootPath)
                ? $"{SettingsUtil.ProjectDir}/Temp/gradleOut/unityLibrary/src/main/assets"
                : rootPath + "/src/main/assets/";

            var streamingPath = Path.GetFullPath(srcPath).Replace('\\', '/');
            if (streamingPath.EndsWith("/"))
            {
                streamingPath = streamingPath + "/";
            }

            if (!Directory.Exists(streamingPath))
            {
                throw new Exception($"[BuildPipeline] ProcessStreamingData {streamingPath} 不存在？？？？");
            }

            foreach (var customFile in LstCustomFiles)
            {
                var file = Path.Combine(Application.streamingAssetsPath, customFile);
                if (!File.Exists(file))
                {
                    throw new Exception($"[BuildPipeline] ProcessStreamingData {file} 不存在？？？？");
                }

                var dst = Path.Combine(streamingPath, customFile);
                File.Copy(file, dst, true);
            }
        }
    }
}
