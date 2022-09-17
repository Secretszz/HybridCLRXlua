using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GameMain.Editor.BuildPipeline.BuildPipelineCore;
using HybridCLR.Editor;
using HybridCLR.Editor.LinkGenerator;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Il2Cpp;
using UnityEditor.UnityLinker;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline : BuildPipelineCallbackBase
    {
        public override void OnPreprocessBuild(BuildReport report)
        {
            Cleanup();

            GenerateReversePInvokeMethod();
        }

        public override string GenerateAdditionalLinkXmlFile(BuildReport report, UnityLinkerBuildPipelineData data)
        {
            LinkGeneratorCommand.GenerateLinkXml();
            return string.Empty;
        }

        private static readonly List<string> LstCustomFiles = new List<string>
        {
            "hotfix.bytes",
            "base.bytes",
            "lua.bytes"
        };

        public override void OnBeforeConvertRun(BuildReport report, Il2CppBuildPipelineData data)
        {
            var target = data.target;

            GenerateScripts(target, false);

            var srcPath = $"{SettingsUtil.ProjectDir}/Temp/StagingArea/" +
                          $"{(target == BuildTarget.Android ? "assets/bin/Data" : "Data")}";
            var streamingPath = Path.Combine(srcPath, "StreamingAssets").Replace('\\', '/');
            if (streamingPath.EndsWith("/"))
            {
                streamingPath = streamingPath + "/";
            }

            if (!Directory.Exists(streamingPath))
            {
                throw new Exception($"[BuildPipeline] OnBeforeConvertRun {streamingPath} 不存在？？？？");
            }

            foreach (var customFile in LstCustomFiles)
            {
                var file = Path.Combine(Application.streamingAssetsPath, customFile);
                if (!File.Exists(file))
                {
                    throw new Exception($"[BuildPipeline] OnBeforeConvertRun {file} 不存在？？？？");
                }

                var dst = Path.Combine(streamingPath, customFile);
                File.Copy(file, dst, true);
            }
        }
    }
}
