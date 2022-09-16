using GameMain.Editor.BuildPipeline.BuildPipelineCore;
using UnityEditor.Build.Reporting;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline : BuildPipelineCallbackBase
    {
        public override void OnPreprocessBuild(BuildReport report)
        {
            Cleanup();
            
            GenerateReversePInvokeMethod();
        }
    }
}
