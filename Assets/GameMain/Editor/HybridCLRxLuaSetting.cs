using UnityEngine;

namespace GameMain.Editor
{
    public class HybridCLRxLuaSetting : ScriptableObject
    {
        [Header("打包player前先生成xlua脚本")]
        public bool CompileXluaBeforeBuildPlayer = true;

        [Header("是否启用global-metadata.dat加密")]
        public bool EnabledEncryptGlobalMetadata = true;

        [Header("自定义加密global-metadata.data的密码")]
        public string CustomGlobalMetadataPassword = "HybridCLRxLuaSalt";
    }
}