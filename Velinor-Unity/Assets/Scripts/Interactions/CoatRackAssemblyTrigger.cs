using UnityEngine;
using Velinor.Persistence;

namespace Velinor.Interactions
{
    /// <summary>
    /// Proximity-based trigger for initiating coat rack assembly.
    /// Located on right side of TalasRoom.
    /// </summary>
    public class CoatRackAssemblyTrigger : MonoBehaviour
    {
        [SerializeField] private float proximityRange = 3f;
        [SerializeField] private CoatRackAssembler assembler;

        private Transform playerTransform;
        private bool playerInRange = false;
        private bool assemblyStarted = false;

        private void Start()
        {
            var playerController = FindAnyObjectByType<PlayerController2D5>();
            if (playerController != null)
                playerTransform = playerController.transform;
        }

        private void Update()
        {
            if (playerTransform == null || assemblyStarted) return;

            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            bool wasInRange = playerInRange;
            playerInRange = distanceToPlayer < proximityRange;

            if (playerInRange && !wasInRange)
            {
                ShowAssemblyPrompt();
            }
            else if (!playerInRange && wasInRange)
            {
                HideAssemblyPrompt();
            }

            if (playerInRange && Input.GetKeyDown(KeyCode.E))
            {
                StartAssembly();
            }
        }

        private void ShowAssemblyPrompt()
        {
            NotificationHelper.ShowInteractionPrompt("Press E to use Assembler for Coat Rack");
        }

        private void HideAssemblyPrompt()
        {
            // NotificationPanelController fades automatically; we just stop showing new ones
        }

        private void StartAssembly()
        {
            assemblyStarted = true;
            HideAssemblyPrompt();

            if (assembler != null)
            {
                assembler.StartAssembly();
            }
            else
            {
                Debug.LogError("CoatRackAssembler not assigned to trigger");
            }
        }

        public void ResetAssembly()
        {
            assemblyStarted = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, proximityRange);
        }
    }
}

