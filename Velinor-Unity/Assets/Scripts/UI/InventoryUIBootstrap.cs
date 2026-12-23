using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Velinor.Inventory;
using Velinor.Economy;

namespace Velinor.UI
{
    [DisallowMultipleComponent]
    public class InventoryUIBootstrap : MonoBehaviour
    {
        [Header("Inventory")]
        [SerializeField] private ItemDatabase itemDatabase;

        private UIPersistenceManager persistence;
        private UnityEngine.EventSystems.EventSystem ownedEventSystem;
        private bool subscribed;

        private void Awake()
        {
            persistence = GetComponent<UIPersistenceManager>();
            EnsureReady();
        }

        public bool EnsureReady()
        {
            if (persistence == null) persistence = GetComponent<UIPersistenceManager>();
            if (persistence != null && !persistence.EnsureOwnership()) return false;
            if (itemDatabase == null)
            {
                Debug.LogError("[InventoryUIBootstrap] Assign the inventory database on UI_Canvas.", this);
                return false;
            }
            var inventoryService = InventoryService.EnsureInstance(itemDatabase);
            Velinor.Interactions.ToolSystem.EnsureInstance(inventoryService);
            CurrencySystem.EnsureInstance();
            EnsureEventSystem();
            if (!subscribed)
            {
                SceneManager.sceneLoaded += OnSceneLoaded;
                SceneManager.sceneUnloaded += OnSceneUnloaded;
                subscribed = true;
            }
            return true;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => EnsureEventSystem();
        private void OnSceneUnloaded(Scene scene) => EnsureEventSystem();

        private void EnsureEventSystem()
        {
            // Clean up stale reference if our owned EventSystem was destroyed
            if (ownedEventSystem != null)
            {
                try
                {
                    // Try to access the gameObject - if it's destroyed, this will fail
                    if (ownedEventSystem.gameObject == null)
                    {
                        ownedEventSystem = null;
                    }
                }
                catch
                {
                    ownedEventSystem = null;
                }
            }

            // Prefer a scene-owned EventSystem; never disable or delete it.
            UnityEngine.EventSystems.EventSystem sceneSystem = null;
            foreach (var candidate in FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Exclude))
            {
                if (candidate != ownedEventSystem && candidate.isActiveAndEnabled)
                {
                    sceneSystem = candidate;
                    break;
                }
            }
            if (sceneSystem != null)
            {
                if (ownedEventSystem != null) ownedEventSystem.gameObject.SetActive(false);
                return;
            }
            if (ownedEventSystem == null)
            {
                var root = new GameObject("UI_EventSystem_Runtime");
                root.SetActive(false);
                ownedEventSystem = root.AddComponent<UnityEngine.EventSystems.EventSystem>();
                var module = root.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
                
                // Try to find and assign VelinorInputActions (should be pre-configured in UI_Canvas prefab)
                var inputActionsAsset = Resources.Load<InputActionAsset>("VelinorInputActions");
                if (inputActionsAsset != null)
                {
                    module.actionsAsset = inputActionsAsset;
                    Debug.Log("[InventoryUIBootstrap] Assigned VelinorInputActions to InputSystemUIInputModule");
                }
                else
                {
                    // Fallback: create default actions only if VelinorInputActions is not found
                    Debug.LogWarning("[InventoryUIBootstrap] VelinorInputActions not found. Using default input actions (slower at runtime).");
                    module.AssignDefaultActions();
                }
                
                DontDestroyOnLoad(root);
            }
            ownedEventSystem.gameObject.SetActive(true);
        }

        private void OnDestroy()
        {
            if (subscribed)
            {
                SceneManager.sceneLoaded -= OnSceneLoaded;
                SceneManager.sceneUnloaded -= OnSceneUnloaded;
            }
            if (ownedEventSystem != null) Destroy(ownedEventSystem.gameObject);
        }
    }
}
