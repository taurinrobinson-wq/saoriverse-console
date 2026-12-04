
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

namespace Unity.AI.Assistant.PlayModeTest
{
    [InitializeOnLoad]
    internal static class PlayModeTestRunner
    {
        static PlayModeTestRunner() {
            string state = SessionState.GetString("PlayModeTest.State", "Idle");
            if (state == "WaitingForCompile") {
                EditorApplication.delayCall += () => {
                    SessionState.SetString("PlayModeTest.State", "EnteringPlayMode");
                    EditorApplication.isPlaying = true;
                };
            } else if (state == "EnteringPlayMode" && EditorApplication.isPlaying) {
                SessionState.SetString("PlayModeTest.State", "InPlayMode");
                EditorApplication.update += Run;
            }
        }

        private static int _frames = 0;
        private static void Run() {
            _frames++;
            if (_frames < 60) return; // 1 second

            var player = GameObject.Find("Player_Lioren");
            var cam = Camera.main;
            if (player != null && cam != null) {
                // Look at face
                player.transform.rotation = Quaternion.Euler(0, 180, 0);
                cam.transform.position = player.transform.position + new Vector3(0, 1.5f, 2f);
                cam.transform.LookAt(player.transform.position + Vector3.up * 1.5f);

                Debug.Log("[Test] Player Pos: " + player.transform.position);
                var rig = player.transform.Find("VelinorRIG");
                if (rig != null) Debug.Log("[Test] Rig Local Pos: " + rig.localPosition);
                
                ScreenCapture.CaptureScreenshot("Assets/PlayModeTest_FaceCheck.png");
                SessionState.SetString("PlayModeTest.ScreenshotPath", "Assets/PlayModeTest_FaceCheck.png");
                Debug.Log("[Test] Screenshot captured.");
            }
            
            var result = new TestResult { success = true, logs = new string[0] };
            SessionState.SetString("PlayModeTest.Result", JsonUtility.ToJson(result));
            SessionState.SetString("PlayModeTest.State", "Done");
            EditorApplication.isPlaying = false;
            EditorApplication.update -= Run;
        }
        [System.Serializable] private class TestResult { public bool success; public string[] logs; }
    }
}