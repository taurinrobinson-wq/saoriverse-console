using UnityEngine;
using System.Collections.Generic;

namespace Velinor
{
    /// <summary>
    /// Makes the 3D player respond dynamically to all environmental lights in the room.
    /// Uses MaterialPropertyBlocks to avoid leaking materials or breaking prefabs.
    /// </summary>
    public class PlayerReactiveLighting : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Color baseAmbientRim = new Color(0, 0, 0, 1f); // Set to black by default
        [SerializeField] private float maxTotalEmission = 2.5f; // Lowered to prevent blowout
        [SerializeField] private float smoothTime = 8f;
        [Tooltip("Strength of the environmental color response.")]
        [SerializeField, Min(0f)] private float lightResponseStrength = 0.4f; // Lowered default
        [Tooltip("Lower values make light influence more noticeable before reaching the source.")]
        [SerializeField, Range(1f, 3f)] private float falloffPower = 2.0f; // Sharper falloff

        private List<Renderer> characterRenderers = new List<Renderer>();
        private List<Light> reactiveLights = new List<Light>();
        private readonly List<Color> rendererEmissions = new List<Color>();
        private readonly List<Material[]> rendererMaterials = new List<Material[]>();
        private MaterialPropertyBlock propBlock;

        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private void Start()
        {
            Initialize();
        }

        public void Initialize()
        {
            characterRenderers.Clear();
            rendererEmissions.Clear();
            rendererMaterials.Clear();
            foreach (var r in GetComponentsInChildren<Renderer>(true))
            {
                // Only skip things that are clearly part of the shadow visual logic
                string n = r.name.ToLower();
                if (n.Contains("decal") || n.Contains("shadow") || n.Contains("snapshot") || n.Contains("visual_internal")) continue;
                
                characterRenderers.Add(r);
                rendererEmissions.Add(baseAmbientRim);
                rendererMaterials.Add(r.sharedMaterials);
                
                // Ensure emission keyword is enabled on the actual materials once
                foreach (var mat in r.sharedMaterials)
                {
                    if (mat != null) mat.EnableKeyword("_EMISSION");
                }
            }

            propBlock = new MaterialPropertyBlock();
            RefreshLightList();
        }

        public void RefreshLightList()
        {
            reactiveLights.Clear();
            var atmo = GameObject.Find("RoomAtmosphere");
            if (atmo == null) atmo = GameObject.Find("SynchronizedLights");
            
            if (atmo != null)
            {
                foreach (var l in atmo.GetComponentsInChildren<Light>())
                {
                    reactiveLights.Add(l);
                }
            }
        }

        private void Update()
        {
            if (propBlock == null || characterRenderers.Count == 0) return;
            float blend = 1f - Mathf.Exp(-smoothTime * Time.deltaTime);

            for (int i = 0; i < characterRenderers.Count; i++)
            {
                Renderer renderer = characterRenderers[i];
                if (renderer == null) continue;
                
                Color weightedLightColor = Color.black;
                float totalLightWeight = 0f;
                Vector3 samplePosition = renderer.bounds.center;

                foreach (var light in reactiveLights)
                {
                    if (light == null || !light.enabled || !light.gameObject.activeInHierarchy || light.range <= 0f) continue;
                    if ((light.cullingMask & (1 << renderer.gameObject.layer)) == 0) continue;
                    
                    float distance = Vector3.Distance(samplePosition, light.transform.position);
                    float factor = Mathf.Pow(Mathf.Clamp01(1f - distance / light.range), falloffPower);
                    float weight = factor * light.intensity;
                    weightedLightColor += light.color * weight;
                    totalLightWeight += weight;
                }

                // Base ambient is now the starting point (typically black)
                Color finalEmission = baseAmbientRim;
                
                if (totalLightWeight > 0.001f)
                {
                    // Normalize the influence and apply the response strength
                    finalEmission += weightedLightColor * (lightResponseStrength / (1f + totalLightWeight * 0.1f));
                }

                // Clamp
                finalEmission.r = Mathf.Min(finalEmission.r, maxTotalEmission);
                finalEmission.g = Mathf.Min(finalEmission.g, maxTotalEmission);
                finalEmission.b = Mathf.Min(finalEmission.b, maxTotalEmission);
                finalEmission.a = 1f;

                rendererEmissions[i] = Color.Lerp(rendererEmissions[i], finalEmission, blend);
                
                Material[] materials = rendererMaterials[i];
                for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
                {
                    Material material = materials[materialIndex];
                    if (material == null || !material.HasProperty(EmissionColorId)) continue;
                    
                    renderer.GetPropertyBlock(propBlock, materialIndex);
                    propBlock.SetColor(EmissionColorId, rendererEmissions[i]);
                    // REMOVED: Texture modulation which was causing the 'always glowing' look
                    renderer.SetPropertyBlock(propBlock, materialIndex);
                }
            }
        }
    }
}




