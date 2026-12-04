using UnityEngine;

namespace Velinor.Utils
{
    /// <summary>
    /// Optimized 2.5D Snapshot Shadow.
    /// Captures a pose-accurate silhouette and projects it onto a grounded visual.
    /// Locks capture orientation and manages Z-depth for 2.5D floor visibility.
    /// </summary>
    [ExecuteAlways]
    [DefaultExecutionOrder(100)]
    public class CharacterSnapshotShadow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private LayerMask characterLayer;
        [SerializeField] private SpriteRenderer shadowRenderer;

        [Header("Shadow Appearance")]
        [SerializeField] private Color shadowColor = new Color(0, 0, 0, 0.45f);
        [SerializeField] private Vector2 shadowScale = new Vector2(1.5f, 0.4f);
        [SerializeField] private Vector3 localOffset = new Vector3(0, -0.07f, 0.05f); 
        [UnityEngine.Serialization.FormerlySerializedAs("shadowSkew")]
        [Tooltip("Rotate the shadow in the screen plane, in degrees.")]
        [SerializeField] private float shadowRotation = 10f;
        [Tooltip("Shear the shadow sideways while keeping its bottom edge fixed. Negative leans left; positive leans right.")]
        [Range(-3f, 3f)]
        [SerializeField] private float shadowShear = 0f;
        [Tooltip("Taper the shadow for perspective. Positive makes the head wider; negative makes it narrower.")]
        [Range(-2f, 2f)]
        [SerializeField] private float shadowTaper = 0f;
        [Tooltip("How fuzzy/soft the shadow edges look.")]
        [Range(0f, 0.05f)]
        [SerializeField] private float shadowBlur = 0.01f;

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

        [Header("Capture Settings")]
        [SerializeField] private int resolution = 256;

        private Camera snapshotCamera;
        private RenderTexture shadowTex;
        private Material shadowMaterial;
        [SerializeField] private Shader silhouetteShader;
        private Texture2D geometryTexture;
        private Sprite geometrySprite;
        private float appliedShear = float.NaN;
        private float appliedTaper = float.NaN;
        private SkinnedMeshRenderer[] captureRenderers;

        private void OnEnable() { Setup(); }
        private void OnDisable() { Cleanup(); }
        private void OnDestroy() { Cleanup(); }

        private void Cleanup()
        {
            if (snapshotCamera != null)
            {
                snapshotCamera.targetTexture = null;
                GameObject camGo = snapshotCamera.gameObject;
                if (Application.isPlaying) Destroy(camGo); else DestroyImmediate(camGo);
                snapshotCamera = null;
            }
            if (shadowRenderer != null)
            {
                if (shadowRenderer.sharedMaterial == shadowMaterial) shadowRenderer.sharedMaterial = null;
                if (shadowRenderer.sprite == geometrySprite) shadowRenderer.sprite = null;
                
                // If we created this visual (internal), destroy it
                if (shadowRenderer.gameObject.name.StartsWith("ShadowVisual_Internal_"))
                {
                    GameObject visualGo = shadowRenderer.gameObject;
                    if (Application.isPlaying) Destroy(visualGo); else DestroyImmediate(visualGo);
                }
                shadowRenderer = null;
            }
            if (shadowTex != null)
            {
                shadowTex.Release();
                if (Application.isPlaying) Destroy(shadowTex); else DestroyImmediate(shadowTex);
                shadowTex = null;
            }
            if (shadowMaterial != null) { if (Application.isPlaying) Destroy(shadowMaterial); else DestroyImmediate(shadowMaterial); shadowMaterial = null; }
            if (geometrySprite != null) { if (Application.isPlaying) Destroy(geometrySprite); else DestroyImmediate(geometrySprite); geometrySprite = null; }
            if (geometryTexture != null) { if (Application.isPlaying) Destroy(geometryTexture); else DestroyImmediate(geometryTexture); geometryTexture = null; }
        }

        private void Setup()
        {
            Cleanup();
            captureRenderers = GetComponentsInChildren<SkinnedMeshRenderer>(true);
            
            // 1. Create Capture Camera (Detached from character to avoid rotation/scale artifacts)
            GameObject camGo = new GameObject("ShadowCaptureCam_Internal_" + gameObject.name);
            camGo.hideFlags = HideFlags.DontSave;
            
            snapshotCamera = camGo.AddComponent<Camera>();
            snapshotCamera.orthographic = true;
            snapshotCamera.orthographicSize = 1.3f;
            snapshotCamera.clearFlags = CameraClearFlags.SolidColor;
            snapshotCamera.backgroundColor = Color.clear;
            snapshotCamera.cullingMask = characterLayer;
            snapshotCamera.enabled = false;
            snapshotCamera.nearClipPlane = 0.1f;
            snapshotCamera.farClipPlane = 20f;

            // 2. Texture
            shadowTex = new RenderTexture(resolution, resolution, 24, RenderTextureFormat.ARGB32);
            shadowTex.Create();
            snapshotCamera.targetTexture = shadowTex;

            // The sprite's own texture must not overwrite the captured silhouette.
            shadowMaterial = new Material(silhouetteShader != null ? silhouetteShader : Shader.Find("Velinor/PlayerSnapshotShadow"));
            shadowMaterial.hideFlags = HideFlags.DontSave;
            shadowMaterial.SetTexture("_ShadowTexture", shadowTex);

            if (shadowRenderer == null)
            {
                GameObject visual = new GameObject("ShadowVisual_Internal_" + gameObject.name);
                visual.hideFlags = HideFlags.DontSave;
                shadowRenderer = visual.AddComponent<SpriteRenderer>();
            }
            
            if (geometrySprite == null)
            {
                geometryTexture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                geometryTexture.hideFlags = HideFlags.DontSave;
                geometryTexture.SetPixels(new[] { Color.white, Color.white, Color.white, Color.white });
                geometryTexture.Apply();
                geometrySprite = Sprite.Create(geometryTexture, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0f), 2f);
                geometrySprite.hideFlags = HideFlags.DontSave;
                shadowRenderer.sprite = geometrySprite;
                appliedShear = float.NaN;
            }
            shadowRenderer.sharedMaterial = shadowMaterial;
            shadowRenderer.sortingOrder = -1;
            shadowRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            shadowRenderer.receiveShadows = false;
            shadowRenderer.gameObject.layer = 0;
        }

        [ContextMenu("Refresh Shadow Preview")]
        public void RefreshShadowPreview()
        {
            LateUpdate();
        }

        private void LateUpdate()
        {
            if (snapshotCamera == null || shadowRenderer == null) return;

            // Frame the full character
            Bounds captureBounds = new Bounds(transform.position, Vector3.zero);
            bool hasBounds = false;
            foreach (var renderer in captureRenderers)
            {
                if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
                if (!hasBounds) { captureBounds = renderer.bounds; hasBounds = true; }
                else captureBounds.Encapsulate(renderer.bounds);
            }
            if (!hasBounds) return;
            snapshotCamera.transform.position = captureBounds.center + Vector3.back * 10f;
            snapshotCamera.transform.rotation = Quaternion.identity;
            snapshotCamera.transform.localScale = Vector3.one;
            snapshotCamera.orthographicSize = Mathf.Max(captureBounds.extents.y, captureBounds.extents.x) * 1.05f;
            snapshotCamera.cullingMask = characterLayer;

            // Position shadow visual in world space
            // This bypasses the character's rotation entirely, preventing flips and glitches,
            // while the texture capture still reflects the character's directional profile.
            // We multiply by character scale to ensure the shadow grows/shrinks with the player.
            float characterScale = transform.localScale.x;

            // Calculate effective shadow length and width
            float effectiveLength = shadowScale.y * characterScale * shadowLengthMultiplier;
            effectiveLength = Mathf.Clamp(effectiveLength, minShadowLength, maxShadowLength);
            float effectiveWidth = shadowScale.x * characterScale * shadowWidthMultiplier;

            // Calculate final position using artistic offsets
            Vector3 artisticOffset = new Vector3(shadowOffsetX, shadowOffsetY, 0) * characterScale;
            Vector3 scaledOffset = (localOffset * characterScale) + artisticOffset;
            
            shadowRenderer.transform.position = transform.position + new Vector3(scaledOffset.x, scaledOffset.y, scaledOffset.z - 0.1f);
            shadowRenderer.transform.rotation = Quaternion.Euler(0, 0, shadowRotation + shadowRotationOffset);
            
            // Apply effective dimensions
            shadowRenderer.transform.localScale = new Vector3(effectiveWidth, effectiveLength, 1f);
            
            float totalShear = shadowShear + shadowSkew;
            if (geometrySprite != null && (appliedShear != totalShear || appliedTaper != shadowTaper))
            {
                // Ensure the renderer doesn't cull when sheared/tapered out of its original 1x1 box
                float horizontalStretch = 1f + Mathf.Abs(totalShear) + Mathf.Abs(shadowTaper);
                shadowRenderer.localBounds = new Bounds(
                    new Vector3(totalShear * 0.5f, 0.5f, 0f),
                    new Vector3(horizontalStretch, 1f, 0.2f));
                appliedShear = totalShear;
                appliedTaper = shadowTaper;
            }

            shadowMaterial.SetColor("_BaseColor", shadowColor);
            shadowMaterial.SetFloat("_ShadowShear", totalShear);
            shadowMaterial.SetFloat("_ShadowTaper", shadowTaper);
            shadowMaterial.SetFloat("_BlurSize", shadowBlur);
            
            snapshotCamera.Render();
        }
    }
}
