using UnityEngine;

namespace Velinor.Scenes
{
    /// <summary>
    /// Handles cave door visual and game logic sequences when the scene starts.
    /// Audio playback is now handled by SceneAudioController for unified management.
    /// </summary>
    public class CaveDoorSequencer : MonoBehaviour
    {
        private void Start()
        {
            // VFX and game logic activation happens here (in subclass or future implementation)
            // Audio is now handled by SceneAudioController.oneShotEntries with triggerOnStart = true
            // This allows unified audio management and real-time volume control
            
            Debug.Log("[CaveDoorSequencer] Started (audio now handled by AudioManager)");
        }
    }
}


