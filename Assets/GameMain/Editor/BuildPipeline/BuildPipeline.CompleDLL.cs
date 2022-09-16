using System.IO;
using GameMain.Editor.BuildPipeline.BuildPipelineCore;
using HybridCLR.Editor;
using UnityEditor;
using UnityEditor.Build.Player;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static void CompileDll(string buildDir, BuildTarget target)
        {
            var group = UnityEditor.BuildPipeline.GetBuildTargetGroup(target);

            Directory.CreateDirectory(buildDir);
            var scr = PlayerBuildInterface.CompilePlayerScripts(new ScriptCompilationSettings
            {
                group = group,
                target = target
            }, buildDir);
            foreach (var ass in scr.assemblies)
            {
                Debug.LogFormat("compile assemblies:{1}/{0}", ass, buildDir);
            }
        }

        private static void CompileDll(BuildTarget target)
        {
            CompileDll(SettingsUtil.GetHotFixDllsOutputDirByTarget(target), target);
        }

        [MenuItem("HybridCLR/CompileDll/ActiveBuildTarget")]
        public static void CompileDllActiveBuildTarget()
        {
            CompileDll(EditorUserBuildSettings.activeBuildTarget);
        }
        
        [MenuItem("HybridCLR/CompileDll/Win64")]
        public static void CompileDllWin64()
        {
            CompileDll(BuildTarget.StandaloneWindows64);
        }

        [MenuItem("HybridCLR/CompileDll/Android")]
        public static void CompileDllAndroid()
        {
            CompileDll(BuildTarget.Android);
        }

        [MenuItem("HybridCLR/CompileDll/IOS")]
        public static void CompileDllIos()
        {
            CompileDll(BuildTarget.iOS);
        }
    }
}
