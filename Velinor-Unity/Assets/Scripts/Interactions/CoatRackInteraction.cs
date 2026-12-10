using UnityEngine;
using System;
using Velinor.Persistence;

namespace Velinor.Interactions
{
    /// <summary>
    /// Handles coat hanging/wearing interaction with the placed coat rack.
    /// Manages clothing state persistence across scenes.
    /// </summary>
    public class CoatRackInteraction : MonoBehaviour
    {
        [SerializeField] private bool isSetup = false;

        private Transform playerCoatTransform;
        private Transform coatRackCoatHook;
        private bool coatIsHung = false;

        public event Action OnCoatHung;
        public event Action OnCoatWorn;

        private void Start()
        {
            if (!isSetup)
            {
                SetupAfterPlacement();
            }

            LoadCoatState();
        }

        public void SetupAfterPlacement()
        {
            isSetup = true;

            SetupPlayerCoat();
            CreateCoatHook();
            ApplyCurrentCoatState();
        }

        private void SetupPlayerCoat()
        {
            var playerController = FindAnyObjectByType<PlayerController2D5>();
            if (playerController != null)
            {
                // Find the coat item on player (adjust based on your hierarchy)
                playerCoatTransform = playerController.transform.Find("Mesh/Coat");
                if (playerCoatTransform == null)
                {
                    playerCoatTransform = playerController.transform.Find("CoatMesh");
                }
            }
        }

        private void CreateCoatHook()
        {
            var hook = new GameObject("CoatHook");
            hook.transform.SetParent(transform);
            hook.transform.localPosition = new Vector3(0, 1.5f, 0);
            coatRackCoatHook = hook.transform;
        }

        private void OnTriggerStay(Collider collision)
        {
            if (!collision.CompareTag("Player")) return;

            if (!coatIsHung)
            {
                ShowHangCoatPrompt();
            }
            else
            {
                ShowWearCoatPrompt();
            }
        }

        private void ShowHangCoatPrompt()
        {
            NotificationHelper.ShowInteractionPrompt("Press E to hang up coat");
        }

        private void ShowWearCoatPrompt()
        {
            NotificationHelper.ShowInteractionPrompt("Press E to wear coat");
        }

        private void HangCoat()
        {
            if (playerCoatTransform != null)
            {
                playerCoatTransform.gameObject.SetActive(false);
            }

            CreateCoatOnRack();
            coatIsHung = true;
            PersistCoatState();
            OnCoatHung?.Invoke();

            NotificationHelper.ShowNotification("Coat hung up");
        }

        private void WearCoat()
        {
            if (playerCoatTransform != null)
            {
                playerCoatTransform.gameObject.SetActive(true);
            }

            RemoveCoatFromRack();
            coatIsHung = false;
            PersistCoatState();
            OnCoatWorn?.Invoke();

            NotificationHelper.ShowNotification("Coat equipped");
        }

        private void CreateCoatOnRack()
        {
            if (playerCoatTransform == null || coatRackCoatHook == null) return;

            var coatClone = Instantiate(playerCoatTransform.gameObject, coatRackCoatHook);
            coatClone.name = "Coat_OnRack";
            coatClone.SetActive(true);

            // Adjust position/rotation for hanging
            coatClone.transform.localPosition = Vector3.zero;
            coatClone.transform.localRotation = Quaternion.identity;
        }

        private void RemoveCoatFromRack()
        {
            var coatOnRack = coatRackCoatHook.Find("Coat_OnRack");
            if (coatOnRack != null)
            {
                Destroy(coatOnRack.gameObject);
            }
        }

        private void ApplyCurrentCoatState()
        {
            if (coatIsHung && playerCoatTransform != null)
            {
                playerCoatTransform.gameObject.SetActive(false);
                CreateCoatOnRack();
            }
            else if (playerCoatTransform != null)
            {
                playerCoatTransform.gameObject.SetActive(true);
                RemoveCoatFromRack();
            }
        }

        private void PersistCoatState()
        {
            // Save to PlayerPrefs for quick access within scene
            PlayerPrefs.SetInt("CoatState_IsHung", coatIsHung ? 1 : 0);
            PlayerPrefs.SetString("CoatState_LastScene", UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);

            // Also save to persistence system for cross-save persistence
            var profileManager = ProfileManager.Instance;
            if (profileManager != null)
            {
                var profileData = profileManager.EffectiveProfile;
                if (profileData != null)
                {
                    // Remove old flag if it exists
                    profileData.gameFlags.RemoveAll(f => f.key == "player_coat_hung");
                    // Add updated flag
                    profileData.gameFlags.Add(new FlagEntry { key = "player_coat_hung", value = coatIsHung });
                    // Save the profile
                    profileManager.SaveActiveProfile();
                }
            }
        }

        private void LoadCoatState()
        {
            // Check persistent state first
            var profileManager = ProfileManager.Instance;
            if (profileManager != null)
            {
                var profileData = profileManager.EffectiveProfile;
                if (profileData != null)
                {
                    var coatFlag = profileData.gameFlags.Find(f => f.key == "player_coat_hung");
                    if (!string.IsNullOrEmpty(coatFlag.key))
                    {
                        coatIsHung = coatFlag.value;
                        return;
                    }
                }
            }

            // Fall back to PlayerPrefs
            if (PlayerPrefs.HasKey("CoatState_IsHung"))
            {
                coatIsHung = PlayerPrefs.GetInt("CoatState_IsHung") == 1;
            }
        }
    }
}
