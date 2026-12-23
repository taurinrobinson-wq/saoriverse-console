using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace Unity.AI.Assistant.PlayModeTest
{
    [InitializeOnLoad]
    internal static class PlayModeTestRunner
    {
        private const string StateKey = "PlayModeTest.State";
        private const string ResultKey = "PlayModeTest.Result";
        private const string ScriptPathKey = "PlayModeTest.ScriptPath";

        static PlayModeTestRunner()
        {
            string state = SessionState.GetString(StateKey, "Idle");
            switch (state)
            {
                case "WaitingForCompile":
                    EditorApplication.delayCall += () =>
                    {
                        SessionState.SetString(StateKey, "EnteringPlayMode");
                        EditorApplication.isPlaying = true;
                    };
                    break;
                case "EnteringPlayMode":
                    if (EditorApplication.isPlaying)
                    {
                        SessionState.SetString(StateKey, "InPlayMode");
                        EditorApplication.update += RunTest;
                    }
                    break;
                case "InPlayMode":
                    EditorApplication.update += RunTest;
                    break;
            }
        }

        private static int _frames = 0;
        private static void RunTest()
        {
            _frames++;
            if (_frames < 60) return; // Wait 1 second roughly
            EditorApplication.update -= RunTest;

            GameObject h = GameObject.Find("ReferenceHumanoid");
            Animator a = h != null ? h.GetComponent<Animator>() : null;
            
            float time1 = -1;
            int hash1 = 0;
            if (a != null)
            {
                var info = a.GetCurrentAnimatorStateInfo(0);
                time1 = info.normalizedTime;
                hash1 = info.fullPathHash;
            }

            // Wait another few frames to see if it moves
            EditorApplication.update += () => {
                _frames++;
                if (_frames < 80) return;
                
                float time2 = -1;
                if (a != null)
                {
                    var info = a.GetCurrentAnimatorStateInfo(0);
                    time2 = info.normalizedTime;
                }

                var res = new TestResult {
                    success = time2 > time1 || (time1 > 0.9f && time2 < 0.1f), // Checking for progression or loop
                    error = (a == null) ? "Animator not found" : (time2 == time1 ? "Animation frozen at " + time1 : null),
                    animState = "Hash: " + hash1 + ", Time1: " + time1 + ", Time2: " + time2
                };

                SessionState.SetString(ResultKey, JsonUtility.ToJson(res));
                SessionState.SetString(StateKey, "Done");
                EditorApplication.isPlaying = false;
                
                EditorApplication.delayCall += () => {
                    string path = SessionState.GetString(ScriptPathKey, "");
                    if (!string.IsNullOrEmpty(path)) AssetDatabase.DeleteAsset(path);
                    SessionState.EraseString(StateKey);
                };
            };
        }

        [System.Serializable]
        private class TestResult {
            public bool success;
            public string error;
            public string animState;
        }
    }
}
