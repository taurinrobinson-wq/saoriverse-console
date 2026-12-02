using UnityEngine;
using UnityEditor;

[InitializeOnLoad]
public static class PlayModeTestRunner
{
    static PlayModeTestRunner()
    {
        EditorApplication.playModeStateChanged += state => {
            if (state == PlayModeStateChange.EnteredPlayMode) {
                EditorApplication.update += Tick;
            }
        };
    }

    private static int frames = 0;
    private static string logs = "";

    private static void Tick()
    {
        if (SessionState.GetString("PlayModeTest.State", "") != "WaitingForCompile") return;
        
        frames++;
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            logs += string.Format("Frame {0}: Pos={1}, Scale={2}, Active={3}\n", 
                frames, player.transform.position, player.transform.localScale, player.activeInHierarchy);
            
            var r = player.GetComponentInChildren<Renderer>();
            if (r != null)
            {
                logs += string.Format("  Renderer {0}: Enabled={1}, Visible={2}, Bounds={3}\n", 
                    r.name, r.enabled, r.isVisible, r.bounds);
            }
        }
        else
        {
            logs += string.Format("Frame {0}: Player NOT FOUND\n", frames);
        }

        if (frames >= 20) {
            EditorApplication.update -= Tick;
            Finish();
        }
    }

    private static void Finish()
    {
        SessionState.SetString("PlayModeTest.Result", logs);
        SessionState.SetString("PlayModeTest.State", "Done");
        EditorApplication.isPlaying = false;
    }
}
