using UnityEngine;

namespace Velinor.Utils
{
    /// <summary>
    /// A reactive procedural animation script that treats the legs as "pushers".
    /// Optimized for 2.5D scaling and directional facing.
    /// </summary>
    public class SimpleCoatFollow : MonoBehaviour
    {
        [Header("Bone References")]
        [SerializeField] private Transform leftKnee;
        [SerializeField] private Transform rightKnee;
        [SerializeField] private Transform[] kiltBonesL;
        [SerializeField] private Transform[] kiltBonesR;

        [Header("Collision Settings")]
        [SerializeField] private float pushRadius = 0.35f;     // Detection distance in local space
        [SerializeField] private float pushStrength = 1.0f;    // General multiplier
        [SerializeField] private float smoothing = 6f;
        
        [Header("Directional Tuning")]
        [SerializeField] private float sidewaysLiftScale = 2.0f; // Multiplier when walking Left/Right
        [SerializeField] private float forwardLiftScale = 0.67f; // Multiplier when walking Up/Down

        [Header("Fixed Axes")]
        [SerializeField] private Vector3 localLiftAxis = Vector3.right;
        [SerializeField] private Vector3 localFlareAxis = Vector3.up;

        private Quaternion[] initialKiltRotationsL;
        private Quaternion[] initialKiltRotationsR;

        private void Start()
        {
            Initialize();
        }

        private void Initialize()
        {
            Animator anim = GetComponent<Animator>();
            if (anim != null)
            {
                if (leftKnee == null) leftKnee = anim.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
                if (rightKnee == null) rightKnee = anim.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            }

            if (kiltBonesL == null || kiltBonesL.Length == 0) kiltBonesL = FindBonesWithKeyword("kilt", ".l");
            if (kiltBonesR == null || kiltBonesR.Length == 0) kiltBonesR = FindBonesWithKeyword("kilt", ".r");

            if (kiltBonesL != null)
            {
                initialKiltRotationsL = new Quaternion[kiltBonesL.Length];
                for (int i = 0; i < kiltBonesL.Length; i++) initialKiltRotationsL[i] = kiltBonesL[i].localRotation;
            }
            if (kiltBonesR != null)
            {
                initialKiltRotationsR = new Quaternion[kiltBonesR.Length];
                for (int i = 0; i < kiltBonesR.Length; i++) initialKiltRotationsR[i] = kiltBonesR[i].localRotation;
            }
        }

        private void OnDisable()
        {
            ResetBones();
        }

        private void OnDestroy()
        {
            ResetBones();
        }

        private void ResetBones()
        {
            if (kiltBonesL != null && initialKiltRotationsL != null)
            {
                for (int i = 0; i < kiltBonesL.Length; i++)
                {
                    if (kiltBonesL[i] != null && i < initialKiltRotationsL.Length)
                        kiltBonesL[i].localRotation = initialKiltRotationsL[i];
                }
            }
            
            if (kiltBonesR != null && initialKiltRotationsR != null)
            {
                for (int i = 0; i < kiltBonesR.Length; i++)
                {
                    if (kiltBonesR[i] != null && i < initialKiltRotationsR.Length)
                        kiltBonesR[i].localRotation = initialKiltRotationsR[i];
                }
            }
        }

        private Transform[] FindBonesWithKeyword(string keyword, string suffix)
        {
            var results = new System.Collections.Generic.List<Transform>();
            foreach (var t in GetComponentsInChildren<Transform>())
            {
                if (t.name.ToLower().Contains(keyword) && t.name.ToLower().EndsWith(suffix)) results.Add(t);
            }
            return results.ToArray();
        }

        private void LateUpdate()
        {
            if (leftKnee != null && kiltBonesL != null && initialKiltRotationsL != null) 
                ApplyPush(leftKnee, kiltBonesL, initialKiltRotationsL, false);
            
            if (rightKnee != null && kiltBonesR != null && initialKiltRotationsR != null) 
                ApplyPush(rightKnee, kiltBonesR, initialKiltRotationsR, true);
        }

        private void ApplyPush(Transform pusher, Transform[] kiltBones, Quaternion[] initials, bool isRight)
        {
            // Calculate Local Space Position
            Vector3 localPusher = transform.InverseTransformPoint(pusher.position);
            
            // Determine directional multiplier based on character facing
            float yRot = transform.eulerAngles.y;
            bool isFacingSideways = Mathf.Abs(Mathf.DeltaAngle(yRot, 90)) < 45 || Mathf.Abs(Mathf.DeltaAngle(yRot, 270)) < 45;
            float dirMultiplier = isFacingSideways ? sidewaysLiftScale : forwardLiftScale;

            for (int i = 0; i < kiltBones.Length; i++)
            {
                Transform bone = kiltBones[i];
                Vector3 localBone = transform.InverseTransformPoint(bone.position);
                
                // XZ local distance
                float dist = Vector2.Distance(new Vector2(localPusher.x, localPusher.z), new Vector2(localBone.x, localBone.z));
                
                float pushAngleLift = 0;
                if (dist < pushRadius)
                {
                    float t = 1f - (dist / pushRadius);
                    float smoothT = t * t * (3f - 2f * t);
                    pushAngleLift = smoothT * pushStrength * dirMultiplier * 45f;
                }

                // Apply relative rotation
                float sideSign = isRight ? -1f : 1f;
                Quaternion liftRot = Quaternion.AngleAxis(-pushAngleLift, localLiftAxis);
                Quaternion flareRot = Quaternion.AngleAxis(pushAngleLift * 0.4f * sideSign, localFlareAxis);
                
                Quaternion target = initials[i] * liftRot * flareRot;
                bone.localRotation = Quaternion.Slerp(bone.localRotation, target, Time.deltaTime * smoothing);
            }
        }
    }
}
