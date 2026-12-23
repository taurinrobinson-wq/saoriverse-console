using UnityEngine;

public class AnimationForceStart : MonoBehaviour
{
    private void Start()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            Debug.Log("[ForceStart] Forcing animator to play 'Locomotion'");
            animator.Play("Locomotion", 0, 0);
        }
    }
}
