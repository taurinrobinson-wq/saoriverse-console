using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using Velinor.Persistence;

namespace Velinor.Interactions
{
    /// <summary>
    /// Data-driven coat rack assembly system with persistent substage tracking.
    /// Each connection has a unique substage ID with independent completion state.
    /// </summary>
    public class CoatRackAssembler : MonoBehaviour
    {
        [Serializable]
        public class CoatRackSubstage
        {
            public string substageId;      // e.g., "1a-1", "1b-2", "3a"
            public string fromPartId;      // The selectable part
            public string toPartId;        // The target part
            public bool isComplete;        // Persistent completion state
            
            public CoatRackSubstage(string id, string from, string to)
            {
                substageId = id;
                fromPartId = from;
                toPartId = to;
                isComplete = false;
            }
        }

        [Serializable]
        public class CoatRackStage
        {
            public string stageId;         // e.g., "1a", "1b", "2a", "2b", "3a", "3b"
            public List<CoatRackSubstage> substages = new();
            
            public bool IsComplete => substages.All(s => s.isComplete);
            public List<CoatRackSubstage> IncompleteSubstages => substages.Where(s => !s.isComplete).ToList();
        }

        public static CoatRackAssembler Instance { get; private set; }

        [SerializeField] private CoatRackPart[] allParts;
        [SerializeField] private CoatRackAssemblyUI assemblyUI;
        [SerializeField] private CoatRackPlacer placer;
        [SerializeField] private Transform coatRackRoot;

        private Dictionary<string, CoatRackPart> partLookup = new();
        private List<CoatRackStage> allStages = new();
        private int currentStageIndex = 0;
        
        private string selectedFromPartId = null;  // Current selection
        private string selectedToPartId = null;    // Current target
        
        // Track highlighted parts to restore properly
        private HashSet<string> currentlyHighlightedParts = new();

        public event Action<string> OnPartSelected;
        public event Action<string, string> OnPartConnected;
        public event Action OnAssemblyComplete;

        private bool isAssemblyMode = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            InitializeParts();
            InitializeAssemblyStages();
        }

        private void InitializeParts()
        {
            partLookup.Clear();
            foreach (var part in allParts)
            {
                partLookup[part.PartId] = part;
                part.OnPartSelected += SelectPart;
            }
        }

        private void InitializeAssemblyStages()
        {
            allStages = new()
            {
                // Stage 1a: Bottom Short Pipes
                new CoatRackStage
                {
                    stageId = "1a",
                    substages = new()
                    {
                        new("1a-1", "Bottom_BottomShortPipe", "Bottom_SixWayConnector"),
                        new("1a-2", "Bottom_LeftSmallPipe", "Bottom_SixWayConnector"),
                        new("1a-3", "Bottom_RightShortPipe", "Bottom_SixWayConnector"),
                        new("1a-4", "Bottom_TopShortPipe", "Bottom_SixWayConnector"),
                    }
                },
                
                // Stage 1b: Bottom Elbows
                new CoatRackStage
                {
                    stageId = "1b",
                    substages = new()
                    {
                        new("1b-1", "Bottom_LeftElbow", "Bottom_LeftSmallPipe"),
                        new("1b-2", "Bottom_RightElbowJoint", "Bottom_RightShortPipe"),
                        new("1b-3", "Bottom_TopElbowJoint", "Bottom_TopShortPipe"),
                        new("1b-4", "Bottom_BottomElbowJoint", "Bottom_BottomShortPipe"),
                    }
                },
                
                // Stage 2a: Top Medium Pipes
                new CoatRackStage
                {
                    stageId = "2a",
                    substages = new()
                    {
                        new("2a-1", "Top_LeftMediumPipe", "Top_T_Connector"),
                        new("2a-2", "Top_RightMediumPipe", "Top_T_Connector"),
                    }
                },
                
                // Stage 2b: Top Elbows
                new CoatRackStage
                {
                    stageId = "2b",
                    substages = new()
                    {
                        new("2b-1", "Top_LeftElbowJoint", "Top_LeftMediumPipe"),
                        new("2b-2", "Top_RightElbowJoint", "Top_RightMediumPipe"),
                    }
                },
                
                // Stage 3a: Long Pipe to Top
                new CoatRackStage
                {
                    stageId = "3a",
                    substages = new()
                    {
                        new("3a-1", "LongPipe", "Top_T_Connector"),
                    }
                },
                
                // Stage 3b: Long Pipe to Bottom
                new CoatRackStage
                {
                    stageId = "3b",
                    substages = new()
                    {
                        new("3b-1", "LongPipe", "Bottom_SixWayConnector"),
                    }
                },
            };
        }

        public void StartAssembly()
        {
            LoadAssemblyState();
            isAssemblyMode = true;
            currentStageIndex = 0;
            
            // Skip completed stages
            while (currentStageIndex < allStages.Count && allStages[currentStageIndex].IsComplete)
            {
                currentStageIndex++;
            }

            assemblyUI.Show();
            UpdateUIForCurrentStage();
        }

        public void SelectPart(string partId)
        {
            if (!isAssemblyMode) return;

            CoatRackStage currentStage = GetCurrentStage();
            if (currentStage == null) return;

            // Check if this part is a valid selectable in the current stage
            var validSubstages = currentStage.IncompleteSubstages
                .Where(s => s.fromPartId == partId)
                .ToList();

            if (validSubstages.Count == 0)
            {
                Debug.Log($"[CoatRack] {partId} is not a valid selection in stage {currentStage.stageId}");
                return;
            }

            // If clicking the already-selected part, deselect it
            if (selectedFromPartId == partId)
            {
                DeselectPart();
                return;
            }

            // Select this part
            selectedFromPartId = partId;
            selectedToPartId = validSubstages[0].toPartId; // Target is determined by first valid substage

            ClearAllHighlights();
            HighlightSelectedAndTarget();

            OnPartSelected?.Invoke(partId);
        }

        private void DeselectPart()
        {
            selectedFromPartId = null;
            selectedToPartId = null;
            ClearAllHighlights();
            HighlightEligibleParts();
        }

        private void HighlightEligibleParts()
        {
            CoatRackStage currentStage = GetCurrentStage();
            if (currentStage == null) return;

            currentlyHighlightedParts.Clear();

            // Highlight all incomplete source parts
            foreach (var substage in currentStage.IncompleteSubstages)
            {
                if (partLookup.TryGetValue(substage.fromPartId, out var part))
                {
                    part.HighlightForSelection();
                    currentlyHighlightedParts.Add(substage.fromPartId);
                }
            }
        }

        private void HighlightSelectedAndTarget()
        {
            if (string.IsNullOrEmpty(selectedFromPartId) || string.IsNullOrEmpty(selectedToPartId))
                return;

            currentlyHighlightedParts.Clear();

            // Highlight selected source
            if (partLookup.TryGetValue(selectedFromPartId, out var sourcePart))
            {
                sourcePart.HighlightForSelection();
                currentlyHighlightedParts.Add(selectedFromPartId);
            }

            // Highlight target
            if (partLookup.TryGetValue(selectedToPartId, out var targetPart))
            {
                targetPart.HighlightForAttachment();
                currentlyHighlightedParts.Add(selectedToPartId);
            }
        }

        private void ClearAllHighlights()
        {
            foreach (var part in allParts)
            {
                part.ClearHighlight();
            }
            currentlyHighlightedParts.Clear();
        }

        public void AttachSelectedPart()
        {
            if (string.IsNullOrEmpty(selectedFromPartId) || !isAssemblyMode) return;

            CoatRackStage currentStage = GetCurrentStage();
            if (currentStage == null) return;

            // Find the matching incomplete substage
            var substage = currentStage.IncompleteSubstages
                .FirstOrDefault(s => s.fromPartId == selectedFromPartId && s.toPartId == selectedToPartId);

            if (substage == null)
            {
                Debug.LogWarning($"No valid incomplete substage for {selectedFromPartId} → {selectedToPartId}");
                return;
            }

            if (!partLookup.TryGetValue(selectedFromPartId, out var fromPart) ||
                !partLookup.TryGetValue(selectedToPartId, out var toPart))
            {
                Debug.LogError("Invalid part references");
                return;
            }

            StartCoroutine(PlayAttachmentAnimation(substage, fromPart, toPart));
        }

        private System.Collections.IEnumerator PlayAttachmentAnimation(
            CoatRackSubstage substage, CoatRackPart fromPart, CoatRackPart toPart)
        {
            ClearAllHighlights();
            
            yield return StartCoroutine(fromPart.PlayAttachAnimation(toPart));

            // Mark substage as complete
            substage.isComplete = true;
            SaveAssemblyState();
            OnPartConnected?.Invoke(substage.fromPartId, substage.toPartId);

            selectedFromPartId = null;
            selectedToPartId = null;

            CoatRackStage currentStage = GetCurrentStage();
            
            if (currentStage.IsComplete)
            {
                // Advance to next stage
                currentStageIndex++;
                if (currentStageIndex >= allStages.Count)
                {
                    CompleteAssembly();
                    yield break;
                }
            }

            // Restore highlighting for remaining eligible parts
            HighlightEligibleParts();
            UpdateUIForCurrentStage();
        }

        private void UpdateUIForCurrentStage()
        {
            CoatRackStage currentStage = GetCurrentStage();
            if (currentStage == null) return;

            var eligibleParts = currentStage.IncompleteSubstages
                .Select(s => s.fromPartId)
                .Distinct()
                .ToList();

            assemblyUI.DisplayStage(currentStage.stageId, eligibleParts);
        }

        private void CompleteAssembly()
        {
            isAssemblyMode = false;
            ClearAllHighlights();
            assemblyUI.TransitionToPlacement();
            OnAssemblyComplete?.Invoke();

            placer.EnablePlacementMode(coatRackRoot);
        }

        public CoatRackStage GetCurrentStage()
        {
            if (currentStageIndex >= 0 && currentStageIndex < allStages.Count)
                return allStages[currentStageIndex];
            return null;
        }

        public bool IsAssemblyComplete() => currentStageIndex >= allStages.Count;

        public bool CanAssemble()
        {
            return !string.IsNullOrEmpty(selectedFromPartId) && !string.IsNullOrEmpty(selectedToPartId);
        }

        public void ExitAssembly()
        {
            isAssemblyMode = false;
            ClearAllHighlights();
            assemblyUI.Hide();
            SaveAssemblyState();
        }

        /// <summary>
        /// Save assembly state to persistence (ProfileData gameFlags).
        /// </summary>
        private void SaveAssemblyState()
        {
            var profileManager = ProfileManager.Instance;
            if (profileManager == null) return;

            var profileData = profileManager.EffectiveProfile;
            if (profileData == null) return;

            // Clear old assembly flags
            profileData.gameFlags.RemoveAll(f => f.key.StartsWith("coatrack_"));

            // Save each substage completion state
            foreach (var stage in allStages)
            {
                foreach (var substage in stage.substages)
                {
                    profileData.gameFlags.Add(new FlagEntry
                    {
                        key = $"coatrack_{substage.substageId}",
                        value = substage.isComplete
                    });
                }
            }

            profileManager.SaveActiveProfile();
        }

        /// <summary>
        /// Load assembly state from persistence and reconstruct the substage completion flags.
        /// </summary>
        private void LoadAssemblyState()
        {
            var profileManager = ProfileManager.Instance;
            if (profileManager == null) return;

            var profileData = profileManager.EffectiveProfile;
            if (profileData == null) return;

            // Load each substage completion state
            foreach (var stage in allStages)
            {
                foreach (var substage in stage.substages)
                {
                    var flag = profileData.gameFlags.Find(f => f.key == $"coatrack_{substage.substageId}");
                    if (!string.IsNullOrEmpty(flag.key))
                    {
                        substage.isComplete = flag.value;
                    }
                }
            }
        }
    }
}

