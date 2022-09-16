using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Il2Cpp;
using UnityEditor.UnityLinker;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameMain.Editor.BuildPipeline.BuildPipelineCore
{
    public class BuildPipelineCallbackBase
    {
        public virtual void OnPreprocessBuild(BuildReport report)
        {
        }

        public virtual void OnProcessScene(Scene scene, BuildReport report)
        {
        }

        public virtual string[] OnFilterAssemblies(BuildOptions buildOptions, string[] assemblies)
        {
            return assemblies;
        }

        public virtual void OnPostBuildPlayerScriptDLLs(BuildReport report)
        {
        }

        //如果必须要用到这个功能，只能自己手动设置link.exe
        /*
        public virtual string GenerateAdditionalLinkXmlFile(BuildReport report, UnityLinkerBuildPipelineData data)
        {
            return string.Empty;
        }
*/
        public virtual void OnBeforeRun(BuildReport report, UnityLinkerBuildPipelineData data)
        {
        }

        public virtual void OnAfterRun(BuildReport report, UnityLinkerBuildPipelineData data)
        {
        }

        public virtual void OnBeforeConvertRun(BuildReport report, Il2CppBuildPipelineData data)
        {
        }

        public virtual void OnPostGenerateGradleAndroidProject(string path)
        {
        }

        public virtual void OnPostprocessBuild(BuildReport report)
        {
        }
    }
}
