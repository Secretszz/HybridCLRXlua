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
    public partial class BuildPipeline : BuildPipelineCallbackBase
    {
        public override void OnPostBuildPlayerScriptDLLs(BuildReport report)
        {
            LinkGeneratorCommand.GenerateLinkXml();
        }

        public override void OnPreprocessBuild(BuildReport report)
        {
            Cleanup();
        }

        public override void OnPostGenerateGradleAndroidProject(string path)
        {
            ProcessStreamingData(BuildTarget.Android, path);
        }

        public override void OnBeforeConvertRun(BuildReport report, Il2CppBuildPipelineData data)
        {
            CopyBuildToolsPath();
            GenerateReversePInvokeMethod();
#if !UNITY_ANDROID
            ProcessStreamingData(data.target);
#endif
        }
    }
}
