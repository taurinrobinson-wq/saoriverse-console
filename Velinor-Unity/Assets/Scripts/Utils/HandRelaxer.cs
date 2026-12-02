using UnityEngine;
using System.Collections.Generic;

namespace Velinor.Utils
{
    /// <summary>
    /// Procedurally relaxes a character's hands by applying rotation offsets to finger bones.
    /// Helpful when animation clips have overly clenched fists.
    /// </summary>
    public class HandRelaxer : MonoBehaviour
    {
        [Header("Settings")]
        [Range(-90f, 90f)]
        public float relaxAmount = -12f; // Slight curve for a natural look
        public float thumbRelaxAmount = -6f;
        public float smoothing = 5f;

        private List<Transform> fingerBones = new List<Transform>();
        private List<Transform> thumbBones = new List<Transform>();
        private Dictionary<Transform, Quaternion> initialRotations = new Dictionary<Transform, Quaternion>();

        private void Start()
        {
            string[] fingers = { "index", "middle", "pinky", "ring" };
            string[] sides = { "l", "r" };

            foreach (var side in sides)
            {
                // Fingers
                foreach (var finger in fingers)
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        string boneName = $"c_{finger}{i}.{side}";
                        Transform t = FindChildRecursive(transform, boneName);
                        if (t != null)
                        {
                            fingerBones.Add(t);
                            initialRotations[t] = t.localRotation;
                        }
                    }
                }

                // Thumbs
                for (int i = 1; i <= 3; i++)
                {
                    string boneName = $"c_thumb{i}.{side}";
                    Transform t = FindChildRecursive(transform, boneName);
                    if (t != null)
                    {
                        thumbBones.Add(t);
                        initialRotations[t] = t.localRotation;
                    }
                }
            }
        }

        private Transform FindChildRecursive(Transform parent, string name)
        {
            if (parent.name == name) return parent;
            foreach (Transform child in parent)
            {
                Transform found = FindChildRecursive(child, name);
                if (found != null) return found;
            }
            return null;
        }

        private void LateUpdate()
        {
            // Apply relaxation as an offset to the animated pose
            // We use the local X axis (common for finger curling)
            foreach (var bone in fingerBones)
            {
                Quaternion relaxRot = Quaternion.Euler(relaxAmount, 0, 0);
                bone.localRotation *= relaxRot;
            }

            foreach (var bone in thumbBones)
            {
                Quaternion relaxRot = Quaternion.Euler(thumbRelaxAmount, 0, 0);
                bone.localRotation *= relaxRot;
            }
        }
    }
}
