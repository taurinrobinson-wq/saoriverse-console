using UnityEngine;

namespace Velinor.Utils
{
    /// <summary>
    /// Manages a simple sprite-based shadow that follows the character.
    /// Scales and adjusts based on character height and movement.
    /// </summary>
    [ExecuteAlways]
    public class SimpleBlobShadow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpriteRenderer shadowSprite;
        [SerializeField] private Transform characterRoot;

        [Header("Settings")]
        [SerializeField] private float baseScale = 0.5f;
        [SerializeField] private float yOffset = -0.8f; // Match the 0.8 unit gap to the ground
        [SerializeField] private Color shadowColor = new Color(0, 0, 0, 0.5f);

        private void OnEnable()
        {
            Initialize();
        }

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (characterRoot == null) characterRoot = transform.parent != null ? transform.parent : transform;
            if (shadowSprite == null) shadowSprite = GetComponent<SpriteRenderer>();
        }

        private void LateUpdate()
        {
            if (shadowSprite == null || characterRoot == null) return;

            // 1. Follow character X and Y (depth) but stay at a fixed Z
            Vector3 pos = characterRoot.position;
            
            // Adjust position to character feet
            transform.position = new Vector3(pos.x, pos.y + yOffset, -0.1f); 
            
            // 2. Lock rotation so the shadow stays flat on the screen plane
            // This prevents the shadow from rotating 'edge-on' to the camera when the character turns
            transform.rotation = Quaternion.identity;

            // 3. Scale based on character root scale
            float charScale = characterRoot.localScale.x;
            float finalScale = baseScale * charScale;
            
            shadowSprite.transform.localScale = new Vector3(finalScale * 1.8f, finalScale, 1f);
            shadowSprite.color = shadowColor;
        }
    }
}
