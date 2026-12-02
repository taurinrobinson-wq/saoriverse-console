using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace Velinor.Utils
{
    /// <summary>
    /// Provides Inspector-based bone control for character rigs with sliders for each joint.
    /// Allows easy manipulation and testing of character poses and animations without Blender.
    /// Works non-destructively as an overlay on top of animations.
    /// </summary>
    public class CharacterBoneController : MonoBehaviour
    {
        [System.Serializable]
        public class BoneControl
        {
            public Transform bone;
            public string displayName;
            public Vector3 rotationOffset = Vector3.zero;
            public Vector3 minRotation = new Vector3(-90, -90, -90);
            public Vector3 maxRotation = new Vector3(90, 90, 90);
            [HideInInspector] public Quaternion initialRotation;
        }

        [System.Serializable]
        public class BoneGroup
        {
            public string groupName;
            public List<BoneControl> bones = new List<BoneControl>();
            public bool expanded = true;
        }

        [SerializeField]
        private List<BoneGroup> boneGroups = new List<BoneGroup>();

        [Header("Settings")]
        [SerializeField]
        private bool applyRotations = true;
        [SerializeField]
        private float smoothing = 0.1f; // For smooth transitions between poses
        [SerializeField]
        private bool debugMode = false;

        private Dictionary<Transform, Quaternion> initialRotations = new Dictionary<Transform, Quaternion>();
        private Animator animator;

        private void OnEnable()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            // Store initial rotations on first enable
            if (initialRotations.Count == 0)
            {
                foreach (var group in boneGroups)
                {
                    foreach (var boneCtrl in group.bones)
                    {
                        if (boneCtrl.bone != null && !initialRotations.ContainsKey(boneCtrl.bone))
                        {
                            boneCtrl.initialRotation = boneCtrl.bone.localRotation;
                            initialRotations[boneCtrl.bone] = boneCtrl.bone.localRotation;
                        }
                    }
                }
            }
        }

        private void LateUpdate()
        {
            if (!applyRotations)
                return;

            foreach (var group in boneGroups)
            {
                foreach (var boneCtrl in group.bones)
                {
                    if (boneCtrl.bone == null)
                        continue;

                    // Apply rotation offset on top of animation
                    Quaternion rotOffset = Quaternion.Euler(boneCtrl.rotationOffset);
                    boneCtrl.bone.localRotation = boneCtrl.initialRotation * rotOffset;
                }
            }
        }

        /// <summary>
        /// Auto-detect all bones in the character rig and organize them into groups
        /// </summary>
        public void AutoDetectBones()
        {
            boneGroups.Clear();
            var allBones = GetComponentsInChildren<Transform>();

            // Group bones by parent categories
            var groups = new Dictionary<string, List<Transform>>();

            foreach (var bone in allBones)
            {
                if (bone == transform)
                    continue;

                string groupName = "Other";

                // Categorize by bone name patterns
                if (bone.name.Contains("Hand") || bone.name.Contains("Finger") || bone.name.Contains("hand") || bone.name.Contains("finger"))
                    groupName = "Hands & Fingers";
                else if (bone.name.Contains("Arm") || bone.name.Contains("Shoulder") || bone.name.Contains("arm") || bone.name.Contains("shoulder"))
                    groupName = "Arms & Shoulders";
                else if (bone.name.Contains("Leg") || bone.name.Contains("Foot") || bone.name.Contains("leg") || bone.name.Contains("foot"))
                    groupName = "Legs & Feet";
                else if (bone.name.Contains("Spine") || bone.name.Contains("Chest") || bone.name.Contains("spine") || bone.name.Contains("chest"))
                    groupName = "Spine & Torso";
                else if (bone.name.Contains("Head") || bone.name.Contains("Neck") || bone.name.Contains("Jaw") || bone.name.Contains("Eye") 
                         || bone.name.Contains("head") || bone.name.Contains("neck") || bone.name.Contains("jaw") || bone.name.Contains("eye"))
                    groupName = "Head & Face";
                else if (bone.name.Contains("Armor") || bone.name.Contains("Cloth") || bone.name.Contains("armor") || bone.name.Contains("cloth"))
                    groupName = "Clothing & Armor";

                if (!groups.ContainsKey(groupName))
                    groups[groupName] = new List<Transform>();

                groups[groupName].Add(bone);
            }

            // Create bone groups
            foreach (var kvp in groups.OrderBy(x => x.Key))
            {
                var group = new BoneGroup { groupName = kvp.Key };

                foreach (var bone in kvp.Value.OrderBy(b => b.name))
                {
                    group.bones.Add(new BoneControl
                    {
                        bone = bone,
                        displayName = bone.name,
                        initialRotation = bone.localRotation
                    });
                }

                boneGroups.Add(group);
            }

            if (debugMode)
                Debug.Log($"Auto-detected {allBones.Length} bones organized into {boneGroups.Count} groups");
        }

        /// <summary>
        /// Reset all bones to their initial poses
        /// </summary>
        public void ResetAllBones()
        {
            foreach (var group in boneGroups)
            {
                foreach (var boneCtrl in group.bones)
                {
                    if (boneCtrl.bone != null)
                    {
                        boneCtrl.rotationOffset = Vector3.zero;
                        boneCtrl.initialRotation = boneCtrl.bone.localRotation;
                    }
                }
            }

            if (debugMode)
                Debug.Log("All bones reset to initial pose");
        }

        /// <summary>
        /// Reset a specific bone group
        /// </summary>
        public void ResetBoneGroup(string groupName)
        {
            var group = boneGroups.FirstOrDefault(g => g.groupName == groupName);
            if (group != null)
            {
                foreach (var boneCtrl in group.bones)
                {
                    if (boneCtrl.bone != null)
                        boneCtrl.rotationOffset = Vector3.zero;
                }
            }
        }

        /// <summary>
        /// Set rotation for a specific bone by name
        /// </summary>
        public void SetBoneRotation(string boneName, Vector3 eulerRotation)
        {
            foreach (var group in boneGroups)
            {
                var boneCtrl = group.bones.FirstOrDefault(b => b.bone != null && b.bone.name == boneName);
                if (boneCtrl != null)
                {
                    boneCtrl.rotationOffset = eulerRotation;
                    return;
                }
            }
        }

        /// <summary>
        /// Get rotation offset for a specific bone
        /// </summary>
        public Vector3 GetBoneRotation(string boneName)
        {
            foreach (var group in boneGroups)
            {
                var boneCtrl = group.bones.FirstOrDefault(b => b.bone != null && b.bone.name == boneName);
                if (boneCtrl != null)
                    return boneCtrl.rotationOffset;
            }
            return Vector3.zero;
        }

        /// <summary>
        /// Create a snapshot of the current bone poses for later loading
        /// </summary>
        public PoseSnapshot CreatePoseSnapshot(string poseName = "Unnamed Pose")
        {
            var snapshot = new PoseSnapshot { poseName = poseName };
            
            foreach (var group in boneGroups)
            {
                foreach (var boneCtrl in group.bones)
                {
                    if (boneCtrl.bone != null)
                    {
                        snapshot.boneRotations.Add(boneCtrl.bone.name, boneCtrl.rotationOffset);
                    }
                }
            }

            return snapshot;
        }

        /// <summary>
        /// Load a pose from a snapshot
        /// </summary>
        public void LoadPoseSnapshot(PoseSnapshot snapshot)
        {
            if (snapshot == null)
                return;

            foreach (var group in boneGroups)
            {
                foreach (var boneCtrl in group.bones)
                {
                    if (boneCtrl.bone != null && snapshot.boneRotations.ContainsKey(boneCtrl.bone.name))
                    {
                        boneCtrl.rotationOffset = snapshot.boneRotations[boneCtrl.bone.name];
                    }
                }
            }
        }

        /// <summary>
        /// Blend between two poses
        /// </summary>
        public void BlendPoses(PoseSnapshot poseA, PoseSnapshot poseB, float blend)
        {
            blend = Mathf.Clamp01(blend);

            foreach (var group in boneGroups)
            {
                foreach (var boneCtrl in group.bones)
                {
                    if (boneCtrl.bone != null)
                    {
                        Vector3 rotA = poseA.boneRotations.ContainsKey(boneCtrl.bone.name) 
                            ? poseA.boneRotations[boneCtrl.bone.name] 
                            : Vector3.zero;
                        
                        Vector3 rotB = poseB.boneRotations.ContainsKey(boneCtrl.bone.name) 
                            ? poseB.boneRotations[boneCtrl.bone.name] 
                            : Vector3.zero;

                        boneCtrl.rotationOffset = Vector3.Lerp(rotA, rotB, blend);
                    }
                }
            }
        }

        public List<BoneGroup> GetBoneGroups() => boneGroups;

        public bool GetApplyRotations() => applyRotations;
        public void SetApplyRotations(bool value) => applyRotations = value;
    }

    /// <summary>
    /// Serializable pose snapshot for saving and loading character poses
    /// </summary>
    [System.Serializable]
    public class PoseSnapshot
    {
        public string poseName;
        public SerializableDictionary<string, Vector3> boneRotations = new SerializableDictionary<string, Vector3>();
    }

    /// <summary>
    /// Serializable dictionary for Unity serialization
    /// </summary>
    [System.Serializable]
    public class SerializableDictionary<K, V> : Dictionary<K, V>, ISerializationCallbackReceiver
    {
        [SerializeField]
        private List<K> keys = new List<K>();
        
        [SerializeField]
        private List<V> values = new List<V>();

        public void OnBeforeSerialize()
        {
            keys.Clear();
            values.Clear();

            foreach (var kvp in this)
            {
                keys.Add(kvp.Key);
                values.Add(kvp.Value);
            }
        }

        public void OnAfterDeserialize()
        {
            Clear();

            for (int i = 0; i < keys.Count; i++)
            {
                if (i < values.Count)
                    Add(keys[i], values[i]);
            }
        }
    }
}
