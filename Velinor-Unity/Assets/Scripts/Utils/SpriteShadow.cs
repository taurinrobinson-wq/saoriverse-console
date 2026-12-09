using UnityEngine;

namespace Velinor.Utils
{
    /// <summary>
    /// Creates a grounded silhouette shadow based on a SpriteRenderer's current sprite.
    /// Values are driven via the inspector to allow for scene-specific light angle adjustments.
    /// 
    /// IMPORTANT: This script disables itself at runtime to preserve manually-set shadow transforms.
    /// All setup happens in the editor only.
    /// </summary>
    [ExecuteAlways]
    public class SpriteShadow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SpriteRenderer sourceRenderer;
        [SerializeField] private SpriteRenderer shadowRenderer;

        [Header("Appearance")]
        [SerializeField] private Color shadowColor = new Color(0, 0, 0, 0.4f);
        [Tooltip("If assigned, this sprite will be used for the shadow instead of the source character's sprite.")]
        [SerializeField] private Sprite shadowSpriteOverride;
        [SerializeField] private bool flipX = false;
        [SerializeField] private bool flipY = false;
        [SerializeField] private Vector2 shadowScale = new Vector2(1.5f, 0.4f);
        [SerializeField] private Vector3 localOffset = new Vector3(0, -0.07f, 0.05f);
        [SerializeField] private float shadowRotation = 10f;
        [Tooltip("Shear the shadow sideways while keeping its bottom edge fixed. Negative leans left; positive leans right.")]
        [Range(-3f, 3f)]
        [SerializeField] private float shadowShear = 0f;
        [Tooltip("Taper the shadow for perspective. Positive makes the head wider; negative makes it narrower.")]
        [Range(-2f, 2f)]
        [SerializeField] private float shadowTaper = 0f;
        [SerializeField] private string sortingLayerName = "";
        [SerializeField] private int sortingOrderOffset = -1;

        [Header("Artistic Controls")]
        [SerializeField] private float shadowLengthMultiplier = 1.0f;
        [SerializeField] private float shadowWidthMultiplier = 1.0f;
        [SerializeField] private float shadowOffsetX = 0.0f;
        [SerializeField] private float shadowOffsetY = 0.0f;
        [SerializeField] private float shadowRotationOffset = 0.0f;
        [Range(-3f, 3f)]
        [SerializeField] private float shadowSkew = 0.0f;
        [SerializeField] private float minShadowLength = 0.1f;
        [SerializeField] private float maxShadowLength = 5.0f;

        private GameObject shadowObject;
        private Material shadowMaterial;
        private float appliedShear = float.NaN;
        private float appliedTaper = float.NaN;

        private void Awake()
        {
            // We now allow this script to run at runtime to support dynamic artistic controls
        }

        private void OnEnable()
        {
            Initialize();
        }

        private void Initialize()
        {
            if (sourceRenderer == null)
            {
                sourceRenderer = GetComponent<SpriteRenderer>();
                if (sourceRenderer == null) sourceRenderer = GetComponentInChildren<SpriteRenderer>();
            }
            
            if (sourceRenderer == null) return;

            // Find or create shadow object
            if (shadowObject == null)
            {
                Transform existing = transform.Find("SpriteShadow_Visual");
                if (existing != null)
                {
                    shadowObject = existing.gameObject;
                }
                else
                {
                    shadowObject = new GameObject("SpriteShadow_Visual");
                    shadowObject.transform.SetParent(transform);
                }
            }

            shadowObject.hideFlags = HideFlags.None;

            // Set up renderer component
            if (shadowRenderer == null)
            {
                shadowRenderer = shadowObject.GetComponent<SpriteRenderer>();
                if (shadowRenderer == null) 
                {
                    shadowRenderer = shadowObject.AddComponent<SpriteRenderer>();
                }
            }

            // Set up material
            if (shadowMaterial == null)
            {
                Shader silhouetteShader = Shader.Find("Custom/SpriteSilhouette");
                if (silhouetteShader != null)
                {
                    shadowMaterial = new Material(silhouetteShader);
                    shadowMaterial.name = "SpriteShadow_Material_Instance";
                    shadowMaterial.hideFlags = HideFlags.HideAndDontSave;
                }
            }

            if (shadowMaterial != null) 
            {
                shadowRenderer.sharedMaterial = shadowMaterial;
            }
            
            UpdateShadow();
        }

        private void LateUpdate()
        {
            // Reinitialize only if components are missing
            if (shadowObject == null || sourceRenderer == null || shadowRenderer == null)
            {
                Initialize();
                return;
            }

            UpdateShadow();
        }

        private void UpdateShadow()
        {
            if (shadowRenderer == null || sourceRenderer == null) 
                return;

            // Sync sprite: Use override if available, otherwise sync with source
            if (shadowSpriteOverride != null)
            {
                shadowRenderer.sprite = shadowSpriteOverride;
            }
            else
            {
                shadowRenderer.sprite = sourceRenderer.sprite;
            }

            shadowRenderer.flipX = sourceRenderer.flipX ^ flipX;
            shadowRenderer.flipY = sourceRenderer.flipY ^ flipY;

            if (shadowRenderer.sprite == null) 
                return;

            // Sync sorting
            shadowRenderer.sortingLayerName = string.IsNullOrEmpty(sortingLayerName) 
                ? sourceRenderer.sortingLayerName 
                : sortingLayerName;
            shadowRenderer.sortingOrder = sourceRenderer.sortingOrder + sortingOrderOffset;

            // Handle Transform
            float characterScale = transform.localScale.x;

            // Calculate effective shadow length and width
            float effectiveLength = shadowScale.y * characterScale * shadowLengthMultiplier;
            effectiveLength = Mathf.Clamp(effectiveLength, minShadowLength, maxShadowLength);
            float effectiveWidth = shadowScale.x * characterScale * shadowWidthMultiplier;

            // Calculate final position using artistic offsets
            Vector3 artisticOffset = new Vector3(shadowOffsetX, shadowOffsetY, 0) * characterScale;
            Vector3 scaledOffset = (localOffset * characterScale) + artisticOffset;
            
            // We use localPosition because shadowObject is a child of the character
            shadowRenderer.transform.localPosition = new Vector3(scaledOffset.x, scaledOffset.y, scaledOffset.z - 0.01f);
            shadowRenderer.transform.localRotation = Quaternion.Euler(0, 0, shadowRotation + shadowRotationOffset);
            
            // Apply effective dimensions
            shadowRenderer.transform.localScale = new Vector3(effectiveWidth, effectiveLength, 1f);

            // Sync material properties
            float totalShear = shadowShear + shadowSkew;
            if (shadowMaterial != null)
            {
                shadowMaterial.SetColor("_BaseColor", shadowColor);
                shadowMaterial.SetFloat("_ShadowShear", totalShear);
                shadowMaterial.SetFloat("_ShadowTaper", shadowTaper);
            }

            // Update bounds to prevent culling when sheared
            if (appliedShear != totalShear || appliedTaper != shadowTaper)
            {
                float horizontalStretch = 1f + Mathf.Abs(totalShear) + Mathf.Abs(shadowTaper);
                shadowRenderer.localBounds = new Bounds(
                    new Vector3(totalShear * 0.5f, 0.5f, 0f),
                    new Vector3(horizontalStretch, 1f, 0.2f));
                appliedShear = totalShear;
                appliedTaper = shadowTaper;
            }
        }

        private void OnDisable()
        {
            // Don't destroy shadow - let Unity manage scene hierarchy
        }

        private void OnDestroy()
        {
            if (shadowMaterial != null)
            {
                if (Application.isPlaying) 
                    Destroy(shadowMaterial);
                else 
                    DestroyImmediate(shadowMaterial);
            }
        }
    }
}
