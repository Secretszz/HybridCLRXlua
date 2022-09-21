using System;
using System.Collections.Generic;
using System.IO;
using HybridCLR.Editor;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        [PostProcessBuild(88)]
        public static void OnPostProcessBuild(BuildTarget target, string targetPath)
        {
            if (target != BuildTarget.iOS)
            {
                Debug.LogWarning("[BuildPipeline::OnPostProcessBuild]" +
                                 "Target is not iPhone. XCodePostProcess will not run");
                return;
            }

            var projPath = Path.GetFullPath(targetPath) + "/Unity-iPhone.xcodeproj/project.pbxproj";

            var proj = new PBXProject();
            proj.ReadFromFile(projPath);

            var targetGuid = proj.GetUnityMainTargetGuid();

            var shellName = "PreBuildIl2CPP";
            var shellPath = "";
            var shellScript = "echo PreBuildIl2CPP";

            var sGuid = proj.AddShellScriptBuildPhase(targetGuid, shellName, shellPath, shellScript);
            Debug.Log($"[BuildPipeline::OnPostProcessBuild] AddShellScriptBuildPhase:{sGuid}");

            proj.WriteToFile(projPath);
        }
    }
}
