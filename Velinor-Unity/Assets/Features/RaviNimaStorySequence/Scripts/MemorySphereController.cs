using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

public class MemorySphereController : MonoBehaviour
{
    public enum PuzzleInteractionState
    {
        Idle,
        Expanding,
        Manipulating,
        Snapping,
        Contracting
    }

    [Header("Configuration")]
    public Transform sphereRoot;
    public float rotationSensitivity = 0.5f;
    public float clickThreshold = 5f; // pixels
    public float clickDurationThreshold = 0.2f; // seconds

    [Header("Materials")]
    public Material faceBaseMaterial;
    public Material faceHighlightMaterial;

    [Header("Interaction Settings")]
    public PuzzleInteractionState currentState = PuzzleInteractionState.Idle;
    public float expansionDistance = 1.2f;
    public float expansionDuration = 0.35f;
    public float neighborSeparationDistance = 1.5f;

    [Header("Rotation Settings")]
    public float focusSpeed = 5f;
    private bool isLocked = false;

    private Vector2 lastPointerPosition;
    private float pressTime;
    private bool isDragging;
    private MemorySphereFace selectedFace;
    private MemorySphereMechanism activeMechanism;
    private Quaternion initialRotation;

    void Start()
    {
        if (sphereRoot != null)
            initialRotation = sphereRoot.localRotation;
            
        var mechanisms = Object.FindObjectsByType<MemorySphereMechanism>(FindObjectsInactive.Include);
        foreach (var m in mechanisms)
        {
            m.Initialize(1.0f);
            MemorySphereFace parentFace = m.GetComponentInParent<MemorySphereFace>();
            if (parentFace != null && parentFace.mechanism == null)
            {
                parentFace.mechanism = m;
            }
        }

        var allFaces = Object.FindObjectsByType<MemorySphereFace>(FindObjectsInactive.Include);
        foreach (var f in allFaces)
        {
            f.SetSelection(false);
        }
    }

    void Update()
    {
        if (currentState == PuzzleInteractionState.Idle || currentState == PuzzleInteractionState.Manipulating)
        {
            HandleInput();
        }
    }

    private void HandleInput()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        Vector2 currentPos = mouse.position.ReadValue();

        if (mouse.leftButton.wasPressedThisFrame)
        {
            lastPointerPosition = currentPos;
            pressTime = Time.time;
            isDragging = false;
            
            activeMechanism = GetMechanismAtPointer(currentPos);
            if (activeMechanism != null)
            {
                MemorySphereFace face = activeMechanism.GetComponentInParent<MemorySphereFace>();
                if (face != null && selectedFace != face)
                {
                    StartCoroutine(PerformSelection(face, activeMechanism));
                }
                else if (face == selectedFace)
                {
                    currentState = PuzzleInteractionState.Manipulating;
                }
            }
        }
        else if (mouse.leftButton.isPressed)
        {
            Vector2 delta = currentPos - lastPointerPosition;
            if (delta.magnitude > clickThreshold || (Time.time - pressTime) > clickDurationThreshold)
            {
                isDragging = true;
                if (activeMechanism != null && currentState == PuzzleInteractionState.Manipulating)
                {
                    activeMechanism.OnDrag(delta);
                }
                else if (!isLocked) 
                {
                    RotateSphere(delta);
                }
            }
            lastPointerPosition = currentPos;
        }
        else if (mouse.leftButton.wasReleasedThisFrame)
        {
            if (activeMechanism != null && currentState == PuzzleInteractionState.Manipulating)
            {
                currentState = PuzzleInteractionState.Snapping;
                activeMechanism.OnRelease();
                StartCoroutine(WaitAndContract());
            }
            else if (!isDragging && (Time.time - pressTime) < clickDurationThreshold)
            {
                if (!TrySelectFace(currentPos))
                {
                    if (selectedFace != null)
                    {
                        StartCoroutine(WaitAndContract());
                    }
                }
            }
        }
    }

    private IEnumerator PerformSelection(MemorySphereFace face, MemorySphereMechanism mechanism)
    {
        if (currentState != PuzzleInteractionState.Idle) yield break;
        
        currentState = PuzzleInteractionState.Expanding;
        isLocked = true;

        yield return StartCoroutine(FocusOnFace(face));

        if (selectedFace != null && selectedFace != face)
        {
            if (activeMechanism != null) activeMechanism.gameObject.SetActive(false);
            yield return StartCoroutine(AnimateExpansion(selectedFace, 0));
            selectedFace.SetSelection(false);
        }

        selectedFace = face;
        activeMechanism = mechanism;
        
        if (activeMechanism == null)
        {
            activeMechanism = face.GetComponentInChildren<MemorySphereMechanism>(true);
        }

        if (activeMechanism != null)
        {
            activeMechanism.gameObject.SetActive(true);
            
            // Explicitly set the snap target to the selected face's transform
            // This ensures GetActiveWord and snapping use the same reference frame
            if (activeMechanism is DodecahedronMechanism dode)
            {
                dode.snapTargetOverride = face.transform;
            }
        }
        
        selectedFace.SetSelection(true);

        yield return StartCoroutine(AnimateExpansion(selectedFace, expansionDistance));
        
        currentState = PuzzleInteractionState.Manipulating;
    }

    private IEnumerator FocusOnFace(MemorySphereFace face)
    {
        if (sphereRoot == null || face == null) yield break;
        Vector3 faceLocalNormal = face.GetComponent<MeshFilter>().sharedMesh.bounds.center.normalized;
        Vector3 cameraDir = (Camera.main.transform.position - sphereRoot.position).normalized;
        Quaternion startRot = sphereRoot.rotation;
        Vector3 currentFaceWorldNormal = sphereRoot.TransformDirection(faceLocalNormal);
        Quaternion rotAdjustment = Quaternion.FromToRotation(currentFaceWorldNormal, cameraDir);
        Quaternion targetRot = rotAdjustment * sphereRoot.rotation;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * focusSpeed;
            sphereRoot.rotation = Quaternion.Slerp(startRot, targetRot, t);
            yield return null;
        }
        sphereRoot.rotation = targetRot;
    }

    private IEnumerator WaitAndContract()
    {
        // Increase wait time slightly to ensure snap is complete
        yield return new WaitForSeconds(0.6f);
        
        if (selectedFace != null)
        {
            currentState = PuzzleInteractionState.Contracting;

            if (activeMechanism != null)
            {
                // Use the face's own outward normal for word retrieval (consistent with snap target)
                Vector3 localNormal = selectedFace.GetComponent<MeshFilter>().sharedMesh.bounds.center.normalized;
                Vector3 worldNormal = selectedFace.transform.TransformDirection(localNormal);
                
                string activeWord = activeMechanism.GetActiveWord(worldNormal);
                
                Debug.Log($"[Puzzle] Transferring '{activeWord}' to Shell Face {selectedFace.name}. Expected Normal: {worldNormal}");
                selectedFace.SetWord(activeWord);
            }

            yield return StartCoroutine(AnimateExpansion(selectedFace, 0));
            selectedFace.SetSelection(false);
            
            if (activeMechanism != null) activeMechanism.gameObject.SetActive(false);
            
            selectedFace = null;
            activeMechanism = null;
        }
        
        isLocked = false;
        currentState = PuzzleInteractionState.Idle;
    }

    private IEnumerator AnimateExpansion(MemorySphereFace face, float targetDistance)
    {
        if (face == null || face.adjacentFaceIds == null) yield break;

        float elapsed = 0;
        List<MemorySphereFace> neighbors = new List<MemorySphereFace>();
        Transform parent = face.transform.parent;
        foreach (int neighborId in face.adjacentFaceIds)
        {
            string neighborName = "Face_" + neighborId.ToString("D2");
            Transform neighborTr = parent.Find(neighborName);
            if (neighborTr != null)
            {
                MemorySphereFace neighborFace = neighborTr.GetComponent<MemorySphereFace>();
                if (neighborFace != null) neighbors.Add(neighborFace);
            }
        }

        while (elapsed < expansionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / expansionDuration;
            float d = Mathf.Lerp(targetDistance == 0 ? expansionDistance : 0, targetDistance, t);
            foreach (var n in neighbors) if(n != null) n.SetOffset(d);
            yield return null;
        }

        foreach (var n in neighbors) if(n != null) n.SetOffset(targetDistance);
    }

    private MemorySphereMechanism GetMechanismAtPointer(Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            MemorySphereMechanism mech = hit.collider.GetComponentInParent<MemorySphereMechanism>();
            if (mech != null) return mech;
        }
        return null;
    }

    private void RotateSphere(Vector2 delta)
    {
        if (sphereRoot == null) return;
        sphereRoot.Rotate(Vector3.up, -delta.x * rotationSensitivity, Space.World);
        sphereRoot.Rotate(Vector3.right, delta.y * rotationSensitivity, Space.World);
    }

    private bool TrySelectFace(Vector2 screenPos)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            MemorySphereFace face = hit.collider.GetComponent<MemorySphereFace>();
            if (face != null)
            {
                StartCoroutine(PerformSelection(face, face.mechanism));
                return true;
            }
        }
        return false;
    }

    public void SelectFace(MemorySphereFace face)
    {
        StartCoroutine(PerformSelection(face, face.mechanism));
    }

    public void ResetSphere()
    {
        if (sphereRoot != null)
            sphereRoot.localRotation = initialRotation;
        if (selectedFace != null)
        {
            selectedFace.SetSelection(false);
            selectedFace = null;
        }
        currentState = PuzzleInteractionState.Idle;
        isLocked = false;
    }
}