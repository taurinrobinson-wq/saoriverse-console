using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class MemorySphereFace : MonoBehaviour
{
    public int faceId;
    public enum FaceType { Pentagon, Hexagon }
    public FaceType type;
    
    public MeshRenderer visualRenderer;
    public MeshFilter visualMeshFilter;
    public TextMeshPro textLabel;

    public int[] adjacentFaceIds;

    public Material highlightMaterial;
    public MemorySphereMechanism mechanism;

    [SerializeField] private bool isSelected = false;
    [SerializeField] private Material originalMaterial;
    [SerializeField] private Vector3 originalLocalPos;
    [SerializeField] private Vector3 outwardDirection;

    void Awake()
    {
        if (outwardDirection == Vector3.zero)
        {
            UpdateOutwardData();
        }
    }

    public void Initialize(int id, FaceType faceType, Material baseMat, Material highlightMat)
    {
        faceId = id;
        type = faceType;
        highlightMaterial = highlightMat;
        
        SetBaseMaterial(baseMat);
        UpdateOutwardData();
    }

    public void SetBaseMaterial(Material mat)
    {
        originalMaterial = mat;
        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null)
        {
            mr.sharedMaterial = originalMaterial;
        }
    }

    public void SetWord(string word)
    {
        if (textLabel == null)
        {
            GameObject go = new GameObject("ShellWordLabel");
            go.transform.SetParent(transform, false);
            textLabel = go.AddComponent<TextMeshPro>();
            textLabel.fontSize = 2.5f;
            textLabel.alignment = TextAlignmentOptions.Center;
            textLabel.color = Color.black; 
            
            // Move high enough to clear the facet center which is indented from vertices
            Vector3 center = GetComponent<MeshFilter>().sharedMesh.bounds.center;
            go.transform.localPosition = center + outwardDirection * 0.2f;
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.up, outwardDirection);
        }
        
        textLabel.text = (word == "BLANK" || string.IsNullOrEmpty(word)) ? "" : word;
        textLabel.enabled = !isSelected;
    }

    public void UpdateOutwardData()
    {
        originalLocalPos = transform.localPosition;
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null)
        {
            outwardDirection = mf.sharedMesh.bounds.center.normalized;
        }
        else
        {
            outwardDirection = transform.up;
        }
    }

    public void SetOffset(float distance)
    {
        transform.localPosition = originalLocalPos + outwardDirection * distance;
    }

    public void SetSelection(bool selected)
    {
        isSelected = selected;
        MeshRenderer mr = GetComponent<MeshRenderer>();
        
        // If we have a mechanism, we hide the flat shell face to show the 3D solid
        // but we only do this if it's actually selected.
        if (mr != null)
        {
            if (mechanism != null)
            {
                mr.enabled = !isSelected;
            }
            mr.sharedMaterial = isSelected ? highlightMaterial : originalMaterial;
        }
        
        if (visualRenderer != null) 
        {
             // Only hide the visual inset if we're showing a 3D solid
             visualRenderer.enabled = (mechanism == null || !isSelected);
        }

        if (textLabel != null)
        {
            textLabel.enabled = !isSelected;
        }
    }

    public bool IsSelected => isSelected;
}