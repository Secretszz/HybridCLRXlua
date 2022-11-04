using System;
using GameMain.Utils;
using HybridCLR.Editor;
using UnityEditor;
using UnityEngine;
using HybridCLR.Editor.Commands;

namespace GameMain.Editor.BuildPipeline
{
    public partial class BuildPipeline
    {
        private static bool CheckPlatform(BuildTarget target)
        {
            return target == EditorUserBuildSettings.activeBuildTarget;
        }

        private static void Prepare()
        {
            OnPrepareDecryptCode();
            ReversePInvokeWrapperGeneratorCommand.GenerateReversePInvokeWrapper();
            AOTReferenceGeneratorCommand.GenerateAOTGenericReference(false);
            MethodBridgeGeneratorCommand.GenerateMethodBridge(false);
        }

        [MenuItem("HybridCLRxLua/Export/ActiveBuildTarget", false, 102)]
        private static void Build_ActiveBuild()
        {
            BuildAssetBundleActiveBuildTarget();

            switch (EditorUserBuildSettings.activeBuildTarget)
            {
                case BuildTarget.Android:
                    Build_Android();
                    break;
                case BuildTarget.StandaloneWindows64:
                    Build_Win64();
                    break;
                case BuildTarget.StandaloneOSX:
                    Build_MacOSX();
                    break;
                case BuildTarget.iOS:
                    Build_iOS();
                    break;
                default:
                    SimpleLog.LogError($"[BuildPipeline::CheckPlatform]" +
                                       $"{EditorUserBuildSettings.activeBuildTarget}" +
                                       $"not support..." +
                                       $"请先切到合适平台再打包");
                    break;
            }
        }

        private static BuildPlayerOptions _bpOption = new BuildPlayerOptions
        {
            scenes = new[] {"Assets/Scenes/GameMain.unity"},
            options = BuildOptions.CompressWithLz4,
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
        };

        [MenuItem("HybridCLRxLua/Export/Win64", false, 201)]
        private static void Build_Win64()
        {
            SimpleLog.Log($"[BuildPipeline::Build_Win64] Begin");
            if (!CheckPlatform(BuildTarget.StandaloneWindows64))
            {
                throw new Exception($"[BuildPipeline::Build_Win64] 请先切到pc平台再打包");
            }

            var outputPath = $"{SettingsUtil.ProjectDir}/Release-Win64";
            var location = $"{outputPath}/HybridCLRXLua.exe";

            SimpleLog.Log($"[BuildPipeline::Build_Win64] BuildPlayer");

            _bpOption.locationPathName = location;
            _bpOption.target = BuildTarget.StandaloneWindows64;
            _bpOption.targetGroup = BuildTargetGroup.Standalone;
            var report = UnityEditor.BuildPipeline.BuildPlayer(_bpOption);
            SimpleLog.Log($"[BuildPipeline::Build_Win64] End");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                SimpleLog.Log($"[BuildPipeline::Build_Win64] BuildPlayer 打包失败:{report.summary.result}");
            }
            else
            {
                Application.OpenURL($"file:///{outputPath}");
            }
        }

        [MenuItem("HybridCLRxLua/Export/Android", false, 202)]
        private static void Build_Android()
        {
            SimpleLog.Log($"[BuildPipeline::Build_Android] Begin");
            if (!CheckPlatform(BuildTarget.Android))
            {
                throw new Exception($"[BuildPipeline::Build_Android] 请先切到Android平台再打包");
            }

            var outputPath = $"{SettingsUtil.ProjectDir}/Release-Android/";
            var location = outputPath + "/HybridCLRXLua.apk";

            SimpleLog.Log($"[BuildPipeline::Build_Android] BuildPlayer");

            _bpOption.locationPathName = location;
            _bpOption.target = BuildTarget.Android;
            _bpOption.targetGroup = BuildTargetGroup.Android;
            var report = UnityEditor.BuildPipeline.BuildPlayer(_bpOption);
            SimpleLog.Log($"[BuildPipeline::Build_Android] End");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                SimpleLog.Log($"[BuildPipeline::Build_Android] BuildPlayer 打包失败:{report.summary.result}");
            }
            else
            {
                Application.OpenURL($"file:///{outputPath}");
            }
        }

        [MenuItem("HybridCLRxLua/Export/OSX", false, 203)]
        private static void Build_MacOSX()
        {
            SimpleLog.Log($"[BuildPipeline::Build_MacOSX] Begin");
            if (!CheckPlatform(BuildTarget.StandaloneOSX))
            {
                throw new Exception($"[BuildPipeline::Build_MacOSX] 请先切到Mac平台再打包");
            }

            var outputPath = $"{SettingsUtil.ProjectDir}/Release-MacOSX";
            var location = $"{outputPath}/HybridCLRXLua.app";

            SimpleLog.Log($"[BuildPipeline::Build_MacOSX] BuildPlayer");

            _bpOption.locationPathName = location;
            _bpOption.target = BuildTarget.StandaloneOSX;
            _bpOption.targetGroup = BuildTargetGroup.Standalone;
            var report = UnityEditor.BuildPipeline.BuildPlayer(_bpOption);
            SimpleLog.Log($"[BuildPipeline::Build_MacOSX] End");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                SimpleLog.Log($"[BuildPipeline::Build_MacOSX] BuildPlayer 打包失败:{report.summary.result}");
            }
            else
            {
                Application.OpenURL($"file:///{location}");
            }
        }

        [MenuItem("HybridCLRxLua/Export/iOS", false, 204)]
        private static void Build_iOS()
        {
            SimpleLog.Log($"[BuildPipeline::Build_iOS] Begin");
            if (!CheckPlatform(BuildTarget.iOS))
            {
                throw new Exception($"[BuildPipeline::Build_iOS] 请先切到iOS平台再打包");
            }

            var outputPath = $"{SettingsUtil.ProjectDir}/Release-iOS/";
            SimpleLog.Log($"[BuildPipeline::Build_iOS] BuildPlayer");

            _bpOption.locationPathName = outputPath;
            _bpOption.target = BuildTarget.iOS;
            _bpOption.targetGroup = BuildTargetGroup.iOS;
            var report = UnityEditor.BuildPipeline.BuildPlayer(_bpOption);
            SimpleLog.Log($"[BuildPipeline::Build_iOS] End");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            {
                SimpleLog.Log($"[BuildPipeline::Build_iOS] BuildPlayer 打包失败:{report.summary.result}");
            }
            else
            {
                Application.OpenURL($"file:///{outputPath}");
            }
        }
    }
}

/*
 [UnityEditor.Callbacks.DidReloadScripts]
private static void OnScriptsReloaded()
{
    if (目前在Clear Lua)
    {
        2. 进行Generate Lua...
        // 强制编译
        UnityEditor.Compilation.CompilationPipeline.RequestScriptCompilation();
    }
    else if (目前在Generate Lua)
    {
        3. 进行Generate Lua之后的操作...
    }
}
 */
