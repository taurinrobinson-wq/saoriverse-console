using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

namespace Velinor.Interactions
{
    /// <summary>
    /// Handles mouse-based placement and positioning of assembled coat rack.
    /// </summary>
    public class CoatRackPlacer : MonoBehaviour
    {
        [SerializeField] private Canvas placementCanvas;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button repositionButton;
        [SerializeField] private TextMeshProUGUI placementInstructions;

        [SerializeField] private float placementHeight = 0.1f;
        [SerializeField] private Plane placementPlane;

        private Transform coatRackRoot;
        private bool isPlacementMode = false;
        private Vector3 lastPlacedPosition;

        private void Start()
        {
            if (confirmButton != null)
                confirmButton.onClick.AddListener(OnConfirmPlacement);

            if (repositionButton != null)
                repositionButton.onClick.AddListener(OnRepositionClicked);

            placementPlane = new Plane(Vector3.up, Vector3.zero);
        }

        public void EnablePlacementMode(Transform root)
        {
            coatRackRoot = root;
            isPlacementMode = true;

            if (placementCanvas != null)
                placementCanvas.enabled = true;

            placementInstructions.text = "Move mouse to position coat rack. Left-click to confirm placement";
            confirmButton.gameObject.SetActive(false);
            repositionButton.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!isPlacementMode || coatRackRoot == null) return;

            UpdateCoatRackPosition();

            if (Input.GetMouseButtonDown(0))
            {
                ShowPlacementConfirmation();
            }
        }

        private void UpdateCoatRackPosition()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (placementPlane.Raycast(ray, out float enter))
            {
                Vector3 hitPoint = ray.origin + ray.direction * enter;
                hitPoint.y = placementHeight;
                coatRackRoot.position = hitPoint;
            }
        }

        private void ShowPlacementConfirmation()
        {
            isPlacementMode = false;
            lastPlacedPosition = coatRackRoot.position;

            placementInstructions.text = "Confirm or reposition the coat rack";
            confirmButton.gameObject.SetActive(true);
            repositionButton.gameObject.SetActive(true);
        }

        private void OnConfirmPlacement()
        {
            FinalizePlacement();
        }

        private void OnRepositionClicked()
        {
            EnablePlacementMode(coatRackRoot);
        }

        private void FinalizePlacement()
        {
            isPlacementMode = false;

            if (placementCanvas != null)
                placementCanvas.enabled = false;

            MakeCoatRackInteractable();
            SaveCoatRackPosition();
        }

        private void MakeCoatRackInteractable()
        {
            // Add collider if needed
            if (coatRackRoot.GetComponent<Collider>() == null)
            {
                var collider = coatRackRoot.gameObject.AddComponent<BoxCollider>();
                collider.isTrigger = false;
            }

            // Add interaction handler
            var interactionHandler = coatRackRoot.gameObject.AddComponent<CoatRackInteraction>();
            interactionHandler.SetupAfterPlacement();
        }

        private void SaveCoatRackPosition()
        {
            // This will be persisted in scene or save file
            PlayerPrefs.SetString("CoatRackPosition", JsonUtility.ToJson(coatRackRoot.position));
        }

        public void LoadCoatRackPosition()
        {
            if (PlayerPrefs.HasKey("CoatRackPosition"))
            {
                string posJson = PlayerPrefs.GetString("CoatRackPosition");
                Vector3 savedPos = JsonUtility.FromJson<Vector3>(posJson);
                coatRackRoot.position = savedPos;
            }
        }
    }
}
