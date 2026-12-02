using UnityEngine;

namespace Velinor.Utils
{
    [DisallowMultipleComponent]
    public class TableDepthOverlay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform player;
        [SerializeField] private SpriteRenderer tableVisual;
        [SerializeField] private BoxCollider2D footprint;
        [SerializeField] private Material behindPlayerMaterial;
        [SerializeField] private Material inFrontOfPlayerMaterial;

        [Header("2.5D Depth")]
        [SerializeField] private float playerFootOffset = 0f;
        [SerializeField] private float playerInFrontZ = 2.0f;  // Increased for 3D arm clearance
        [SerializeField] private float playerBehindZ = -2.0f; // Increased for 3D arm clearance
        [SerializeField] private float crossingMargin = 0.05f;
        
        [Header("Perspective Tuning")]
        [Tooltip("Slants the crossing line to match 2-point perspective. Positive = slants up-to-the-right.")]
        [SerializeField] private float thresholdSkew = 0.15f; 

        private bool playerIsInFront;
        private bool initialized;

        private void OnEnable()
        {
            initialized = false;
            RefreshDepth();
        }

        private void LateUpdate()
        {
            RefreshDepth();
        }

        [ContextMenu("Refresh Table Depth")]
        public void RefreshDepth()
        {
            if (player == null || tableVisual == null || footprint == null) return;
            
            // Calculate perspective-adjusted threshold
            // The crossing line is no longer horizontal; it slants based on player X position.
            float localX = player.position.x - transform.position.x;
            float skewedThreshold = footprint.bounds.center.y + (localX * thresholdSkew);
            
            float delta = player.position.y + playerFootOffset - skewedThreshold;
            
            if (!initialized) playerIsInFront = delta < 0f;
            else if (delta < -crossingMargin) playerIsInFront = true;
            else if (delta > crossingMargin) playerIsInFront = false;
            initialized = true;

            Vector3 visualPosition = tableVisual.transform.position;
            visualPosition.z = playerIsInFront ? playerInFrontZ : playerBehindZ;
            tableVisual.transform.position = visualPosition;
            
            Material target = playerIsInFront ? behindPlayerMaterial : inFrontOfPlayerMaterial;
            if (target != null && tableVisual.sharedMaterial != target) tableVisual.sharedMaterial = target;
            
            // Player is Order 0. Table is -2 (behind) or 2 (in front)
            tableVisual.sortingOrder = playerIsInFront ? -2 : 2;
        }
    }
}
