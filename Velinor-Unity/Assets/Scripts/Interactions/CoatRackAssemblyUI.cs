using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

namespace Velinor.Interactions
{
    /// <summary>
    /// Tabletop interface for assembly interaction.
    /// Displays parts grid and attach button.
    /// Works with the substage-based assembly system.
    /// </summary>
    public class CoatRackAssemblyUI : MonoBehaviour
    {
        [SerializeField] private Canvas assemblyCanvas;
        [SerializeField] private Image tabletopGraphic;
        [SerializeField] private GridLayoutGroup partsGrid;
        [SerializeField] private Button attachButton;
        [SerializeField] private Button placementButton;
        [SerializeField] private TextMeshProUGUI stageNameText;
        [SerializeField] private TextMeshProUGUI instructionText;

        [SerializeField] private GameObject partButtonPrefab;

        private CoatRackAssembler assembler;
        private Dictionary<string, Button> partButtons = new();

        private void Start()
        {
            assembler = CoatRackAssembler.Instance;

            if (attachButton != null)
            {
                attachButton.onClick.AddListener(OnAttachClicked);
                UpdateAttachButtonState();
            }

            if (placementButton != null)
                placementButton.onClick.AddListener(OnPlacementClicked);

            Hide();
        }

        private void Update()
        {
            // Update attach button availability based on current selection
            if (attachButton != null)
                UpdateAttachButtonState();
        }

        private void UpdateAttachButtonState()
        {
            if (assembler == null)
            {
                attachButton.interactable = false;
                return;
            }

            attachButton.interactable = assembler.CanAssemble();
        }

        public void Show()
        {
            if (assemblyCanvas != null)
                assemblyCanvas.enabled = true;

            instructionText.text = "Select parts to attach";
            attachButton.interactable = false;
        }

        public void Hide()
        {
            if (assemblyCanvas != null)
                assemblyCanvas.enabled = false;

            foreach (var button in partButtons.Values)
            {
                Destroy(button.gameObject);
            }
            partButtons.Clear();
        }

        public void DisplayStage(string stageId, List<string> eligiblePartIds)
        {
            stageNameText.text = $"Stage {stageId}";

            // Clear previous part display
            foreach (var button in partButtons.Values)
            {
                Destroy(button.gameObject);
            }
            partButtons.Clear();

            // Create part selection buttons for eligible parts
            foreach (var partId in eligiblePartIds)
            {
                if (partButtonPrefab != null && partsGrid != null)
                {
                    var buttonGo = Instantiate(partButtonPrefab, partsGrid.transform);
                    var button = buttonGo.GetComponent<Button>();
                    var text = buttonGo.GetComponentInChildren<TextMeshProUGUI>();

                    if (button != null && text != null)
                    {
                        text.text = partId;
                        button.onClick.AddListener(() => assembler.SelectPart(partId));
                        partButtons[partId] = button;
                    }
                }
            }
        }

        public void TransitionToPlacement()
        {
            Hide();
            instructionText.text = "Position the coat rack";
            if (placementButton != null)
                placementButton.interactable = true;
        }

        private void OnAttachClicked()
        {
            if (assembler != null)
            {
                assembler.AttachSelectedPart();
            }
        }

        private void OnPlacementClicked()
        {
            // Placement logic handled by CoatRackPlacer
        }
    }
}

