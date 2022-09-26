using GameMain.Editor.BuildPipeline.BuildPipelineCore;
using HybridCLR.Editor.Commands;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Il2Cpp;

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

            Prepare();
        }

        public override void OnPostGenerateGradleAndroidProject(string path)
        {
#if UNITY_ANDROID
            PostStreamingData(BuildTarget.Android, path + "/src/main/assets/");
#endif
        }

        public override void OnBeforeConvertRun(BuildReport report, Il2CppBuildPipelineData data)
        {
            CopyBuildToolsPath();

            GenerateDllActiveBuildTarget();
#if !UNITY_ANDROID && !UNITY_IPHONE
            PostStreamingData(data.target);
#endif
        }
    }
}
