using UnityEngine;

namespace Velinor.Management
{
    /// <summary>
    /// Synchronizes 2D visual glows and 3D point lights for TalasRoom to sell the 2.5D illusion.
    /// Matches the window light, neon strips, and table lamps.
    /// </summary>
    public class TalasRoomLightingSetup : MonoBehaviour
    {
        [Header("Window Light (Top Right)")]
        public Color windowColor = new Color(0.85f, 0.95f, 1.0f);
        public float windowIntensity = 3.5f;

        [Header("Neon Strips (Back Wall)")]
        public Color neonColor = new Color(0.2f, 0.8f, 1.0f);
        public float neonIntensity = 2.0f;

        [Header("Lamps (Warm)")]
        public Color lampColor = new Color(1.0f, 0.7f, 0.4f);
        public float lampIntensity = 1.2f;

        private void Start()
        {
            // Keep authored positions, intensities, extra sources, and tracked references.
            if (transform.Find("SynchronizedLights") == null)
                SetupLighting();
        }

        [ContextMenu("Setup Lighting")]
        public void SetupLighting()
        {
            // Clean up existing
            Transform existing = transform.Find("SynchronizedLights");
            if (existing != null) DestroyImmediate(existing.gameObject);

            GameObject root = new GameObject("SynchronizedLights");
            root.transform.SetParent(transform);
            root.transform.localPosition = Vector3.zero;

            // 1. Window Light
            CreateSynchronizedSource(root, "Window", new Vector3(7.5f, 3.5f, 0), windowColor, windowIntensity, 20f, 2.5f);

            // 2. Neon Strips
            CreateSynchronizedSource(root, "Neon_L", new Vector3(-7f, 1.8f, 0), neonColor, neonIntensity, 12f, 1.5f);
            CreateSynchronizedSource(root, "Neon_R", new Vector3(6f, 1.8f, 0), neonColor, neonIntensity, 12f, 1.5f);

            // 3. Lamps
            CreateSynchronizedSource(root, "Lamp_Desk", new Vector3(-3.2f, -1.8f, 0), lampColor, lampIntensity, 8f, 1.0f);
            CreateSynchronizedSource(root, "Lamp_Bed", new Vector3(4.8f, -1.5f, 0), lampColor, lampIntensity, 8f, 1.0f);
        }

        private void CreateSynchronizedSource(GameObject root, string name, Vector3 pos, Color color, float intensity, float range, float glowScale)
        {
            GameObject source = new GameObject(name + "_Source");
            source.transform.SetParent(root.transform);
            source.transform.localPosition = pos;

            // 3D Light (for character)
            Light l = source.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = color;
            l.intensity = intensity;
            l.range = range;

            // 2D Glow (visual atmosphere)
            GameObject glow = new GameObject(name + "_Glow");
            glow.transform.SetParent(source.transform);
            glow.transform.localPosition = new Vector3(0, 0, -0.5f); // Slightly in front of BG
            glow.transform.localScale = Vector3.one * glowScale;

            SpriteRenderer sr = glow.AddComponent<SpriteRenderer>();
            sr.sprite = CreateGlowSprite();
            sr.color = new Color(color.r, color.g, color.b, 0.4f);
            sr.sortingLayerName = "Background";
            sr.sortingOrder = 1; // On top of BG image
        }

        private Sprite CreateGlowSprite()
        {
            int res = 64;
            Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
            for (int y = 0; y < res; y++) {
                for (int x = 0; x < res; x++) {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(res / 2f, res / 2f));
                    float alpha = Mathf.Clamp01(1f - (dist / (res / 2f)));
                    alpha = Mathf.Pow(alpha, 2f);
                    tex.SetPixel(x, y, new Color(1, 1, 1, alpha));
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f));
        }
    }
}
