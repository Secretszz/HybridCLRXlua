using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GameMain.Utils;
using UnityEngine;
using UnityEngine.Networking;

namespace GameMain.Scripts
{
    public partial class GameRoot
    {
        private IEnumerator ItorLoadData(string fileName, string password, Action<Dictionary<string, byte[]>> callback)
        {
            GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] {fileName}");
            byte[] bytes = null;
            var writablePath = Path.Combine(Application.persistentDataPath, fileName).Replace('\\', '/');
            if (File.Exists(writablePath))
            {
                GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] {fileName} from {writablePath}");
                bytes = File.ReadAllBytes(writablePath);
            }

            if (bytes == null || bytes.Length == 0)
            {
                var streamingPath = Path.Combine(Application.streamingAssetsPath, fileName).Replace('\\', '/');
                if (!streamingPath.Contains("://"))
                {
                    streamingPath = "file://" + streamingPath;
                }

                GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] {fileName} from {streamingPath}");

                var req = UnityWebRequest.Get(streamingPath);
                yield return req.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
                if (req.result != UnityWebRequest.Result.Success)
                {
                    GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] error:{req.error}");
                    callback?.Invoke(null);
                    yield break;
                }
#else
                if (req.isHttpError || req.isNetworkError)
                {
                    GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] error:{req.error}");
                    callback?.Invoke(null);
                    yield break;
                }
#endif
                bytes = req.downloadHandler?.data;
            }

            if (bytes == null || bytes.Length == 0)
            {
                GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] bytes is empty!");
                callback?.Invoke(null);
                yield break;
            }

            GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] {fileName} load ok!");

            yield return null;

            bytes = XXTEA.Decrypt(bytes, password);
            using var ms = new MemoryStream(bytes);

            using var output = new MemoryStream(bytes.Length);
            if (!Utils.Utility.Decompress(ms, output))
            {
                GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] Decompress {fileName} error!");
                callback?.Invoke(null);
                yield break;
            }

            output.Seek(0, SeekOrigin.Begin);
            var dictBytes = new Dictionary<string, byte[]>();
            {
                using var br = new BinaryReader(output);
                var count = br.ReadInt32();
                for (var i = 0; i < count; ++i)
                {
                    var fn = br.ReadString();
                    var cnt = br.ReadInt32();
                    var buf = br.ReadBytes(cnt);

                    dictBytes.Add(fn, buf);
                }
            }

            GameMain.Utils.SimpleLog.Log($"[GameRoot::LoadData] {fileName} finished!");

            callback?.Invoke(dictBytes);
        }
    }
}
