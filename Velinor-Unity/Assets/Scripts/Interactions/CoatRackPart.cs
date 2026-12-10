using UnityEngine;
using System;
using System.Collections;

namespace Velinor.Interactions
{
    /// <summary>
    /// Individual coat rack part with 3D rim glow highlight and attachment animation.
    /// </summary>
    public class CoatRackPart : MonoBehaviour
    {
        [SerializeField] private string partId;
        [SerializeField] private Renderer partRenderer;
        [SerializeField] private Light rimGlowLight;
        [SerializeField] private Material glowMaterial;
        [SerializeField] private float attachmentAnimationDuration = 1.5f;
        [SerializeField] private AnimationCurve attachmentEase = AnimationCurve.EaseInOut(0, 0, 1, 1);

        private Material glowMaterialInstance;
        private Color originalEmission;
        private float originalLightIntensity;

        [Header("Glow Settings")]
        [SerializeField] private Color selectionGlowColor = Color.yellow;
        [SerializeField] private Color attachmentGlowColor = Color.cyan;
        [SerializeField] private float glowIntensity = 2.0f;

        public string PartId => partId;

        public event Action<string> OnPartSelected; // partId

        private void Start()
        {
            if (partRenderer == null)
                partRenderer = GetComponent<Renderer>();

            if (glowMaterial != null)
            {
                glowMaterialInstance = new Material(glowMaterial);
                partRenderer.material = glowMaterialInstance;
                originalEmission = glowMaterialInstance.GetColor("_EmissionColor");
            }

            if (rimGlowLight != null)
                originalLightIntensity = rimGlowLight.intensity;
        }

        public void HighlightForSelection()
        {
            SetGlowColor(selectionGlowColor, glowIntensity);
        }

        public void HighlightForAttachment()
        {
            SetGlowColor(attachmentGlowColor, glowIntensity * 1.5f);
        }

        public void ClearHighlight()
        {
            SetGlowColor(originalEmission, 0f);
        }

        private void SetGlowColor(Color color, float intensity)
        {
            if (glowMaterialInstance == null) return;

            glowMaterialInstance.SetColor("_EmissionColor", color * intensity);

            if (rimGlowLight != null)
            {
                rimGlowLight.intensity = Mathf.Lerp(0f, originalLightIntensity, intensity / glowIntensity);
                rimGlowLight.color = color;
            }
        }

        public IEnumerator PlayAttachAnimation(CoatRackPart targetPart)
        {
            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;

            Vector3 endPos = targetPart.transform.position;
            Quaternion endRot = targetPart.transform.rotation;

            float elapsed = 0f;

            while (elapsed < attachmentAnimationDuration)
            {
                elapsed += Time.deltaTime;
                float t = attachmentEase.Evaluate(elapsed / attachmentAnimationDuration);

                transform.position = Vector3.Lerp(startPos, endPos, t);
                transform.rotation = Quaternion.Lerp(startRot, endRot, t);

                // Rotate part as if threading/screwing
                float screwRotation = t * 360f * 3; // 3 full rotations
                transform.RotateAround(targetPart.transform.position, Vector3.up, screwRotation * Time.deltaTime);

                yield return null;
            }

            transform.position = endPos;
            transform.rotation = endRot;

            ClearHighlight();
        }

        public void OnMouseDown()
        {
            OnPartSelected?.Invoke(partId);
        }
    }
}
