using UnityEngine;

[DefaultExecutionOrder(100)] // Run after Animator
public class PostureCorrection : MonoBehaviour
{
    private Animator animator;
    
    [Header("Correction Settings")]
    [SerializeField] private float shoulderBackAngle = 15f; // Pull shoulders back more
    [SerializeField] private float spineUprightAngle = 8f;  // Straighten spine more
    [SerializeField] private float swayReduction = 0.5f;    // 0 = no reduction, 1 = force neutral
    
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void LateUpdate()
    {
        if (animator == null) return;

        // 1. Straighten the Spine/Chest
        Transform spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        Transform chest = animator.GetBoneTransform(HumanBodyBones.Chest);
        Transform upperChest = animator.GetBoneTransform(HumanBodyBones.UpperChest);

        if (spine != null) spine.Rotate(Vector3.left, spineUprightAngle * 0.5f, Space.Self);
        if (chest != null) chest.Rotate(Vector3.left, spineUprightAngle * 0.5f, Space.Self);
        if (upperChest != null) upperChest.Rotate(Vector3.left, spineUprightAngle * 0.5f, Space.Self);

        // 2. Pull Shoulders Back and Reduce Sway
        Transform leftShoulder = animator.GetBoneTransform(HumanBodyBones.LeftShoulder);
        Transform rightShoulder = animator.GetBoneTransform(HumanBodyBones.RightShoulder);
        
        // Use UpperArm if shoulders are missing or for better results
        Transform leftArm = animator.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        Transform rightArm = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);

        // Reduce Y/Z sway by lerping local rotation towards a more "back and down" posture
        if (leftArm != null)
        {
            leftArm.Rotate(Vector3.up, shoulderBackAngle, Space.Self);
            // Optional: damp side-sway (local X/Z) if the model is too "stylized"
            Quaternion targetRot = Quaternion.Euler(leftArm.localEulerAngles.x, leftArm.localEulerAngles.y, 0);
            leftArm.localRotation = Quaternion.Slerp(leftArm.localRotation, targetRot, swayReduction);
        }

        if (rightArm != null)
        {
            rightArm.Rotate(Vector3.up, -shoulderBackAngle, Space.Self);
            Quaternion targetRot = Quaternion.Euler(rightArm.localEulerAngles.x, rightArm.localEulerAngles.y, 0);
            rightArm.localRotation = Quaternion.Slerp(rightArm.localRotation, targetRot, swayReduction);
        }
    }
}

