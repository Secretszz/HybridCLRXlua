using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameMain.Scripts
{
    public class ConsoleToSceen : MonoBehaviour
    {
        const int maxLines = 50;
        const int maxLineLength = 120;
        private string _logStr = "";

        private readonly List<string> _lines = new List<string>();

        void OnEnable()
        {
            Application.logMessageReceived += Log;
        }

        void OnDisable()
        {
            Application.logMessageReceived -= Log;
        }

        private void Log(string logString, string stackTrace, LogType type)
        {
            foreach (var line in logString.Split('\n'))
            {
                if (line.Length <= maxLineLength)
                {
                    _lines.Add(line);
                    continue;
                }

                var lineCount = line.Length / maxLineLength + 1;
                for (var i = 0; i < lineCount; i++)
                {
                    if ((i + 1) * maxLineLength <= line.Length)
                    {
                        _lines.Add(line.Substring(i * maxLineLength, maxLineLength));
                    }
                    else
                    {
                        _lines.Add(line.Substring(i * maxLineLength, line.Length - i * maxLineLength));
                    }
                }
            }

            if (_lines.Count > maxLines)
            {
                _lines.RemoveRange(0, _lines.Count - maxLines);
            }

            _logStr = string.Join("\n", _lines);
        }

        void OnGUI()
        {
            GUILayout.Label(_logStr, new GUIStyle {fontSize = 24});
        }
    }
}
