using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class TruncatedIcosahedronShell : MonoBehaviour
{
    [Header("Settings")]
    public float edgeLength = 1.0f;
    public float visualInset = 0.05f;

    [Header("Materials")]
    public Material faceBaseMaterial;
    public Material faceHighlightMaterial;
    public Material faceVisualMaterial;

    [Header("Output")]
    public string meshSavePath = "Assets/Features/RaviNimaStorySequence/Meshes";

    [Header("Special Faces")]
    public int dodecahedronFaceId = 0;
    public Material dodecahedronMaterial;
    public int pyramidFaceId = 12;
    public Material pyramidMaterial;

    [ContextMenu("Build Shell")]
    public void Build()
    {
        // Clean up existing children
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        TruncatedIcosahedronGeometry.FaceData[] faceData = TruncatedIcosahedronGeometry.Generate(edgeLength);

#if UNITY_EDITOR
        EnsureMeshFolderExists();
#endif

        foreach (var data in faceData)
        {
            Material mat = faceBaseMaterial;
            if (data.id == dodecahedronFaceId) mat = dodecahedronMaterial;
            else if (data.id == pyramidFaceId) mat = pyramidMaterial;
            
            CreateFaceGameObject(data, mat);
        }

#if UNITY_EDITOR
        AssetDatabase.SaveAssets();
#endif
        Debug.Log($"Truncated Icosahedron Shell Built: {faceData.Length} faces created.");
    }

    private void CreateFaceGameObject(TruncatedIcosahedronGeometry.FaceData data, Material faceMat)
    {
        string name = $"Face_{data.id:D2}";
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;

        MeshFilter mf = go.AddComponent<MeshFilter>();
        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        MeshCollider mc = go.AddComponent<MeshCollider>();
        MemorySphereFace faceComp = go.AddComponent<MemorySphereFace>();

        Mesh mesh = CreatePolygonMesh(data.vertices, name + "_Mesh");
        mf.sharedMesh = mesh;
        mc.sharedMesh = mesh;

        faceComp.Initialize(data.id, data.type, faceMat, faceHighlightMaterial);
        faceComp.adjacentFaceIds = data.adjacentFaceIds;

        // Create visual sub-mesh (inset)
        GameObject visualGo = new GameObject("FaceVisual");
        visualGo.transform.SetParent(go.transform, false);
        visualGo.transform.localPosition = Vector3.zero;
        visualGo.transform.localRotation = Quaternion.identity;

        MeshFilter vmf = visualGo.AddComponent<MeshFilter>();
        MeshRenderer vmr = visualGo.AddComponent<MeshRenderer>();

        Mesh vMesh = CreatePolygonMesh(data.vertices, name + "_VisualMesh", visualInset, data.center);
        vmf.sharedMesh = vMesh;
        vmr.sharedMaterial = faceVisualMaterial;

        faceComp.visualMeshFilter = vmf;
        faceComp.visualRenderer = vmr;

#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            AssetDatabase.CreateAsset(mesh, $"{meshSavePath}/{mesh.name}.asset");
            AssetDatabase.CreateAsset(vMesh, $"{meshSavePath}/{vMesh.name}.asset");
        }
#endif
    }

    private Mesh CreatePolygonMesh(Vector3[] faceVertices, string meshName, float inset = 0f, Vector3 center = default)
    {
        Mesh mesh = new Mesh();
        mesh.name = meshName;

        if (center == default)
        {
            center = Vector3.zero;
            foreach (var v in faceVertices) center += v;
            center /= faceVertices.Length;
        }

        // We use a fan approach with a center vertex for the mesh
        Vector3[] vertices = new Vector3[faceVertices.Length + 1];
        vertices[0] = center * (1f - inset);
        for (int i = 0; i < faceVertices.Length; i++)
        {
            Vector3 v = faceVertices[i];
            if (inset > 0)
            {
                v = Vector3.Lerp(v, center, inset);
            }
            vertices[i + 1] = v;
        }

        // Determine if faceVertices are wound CW or CCW relative to the outward normal
        Vector3 v1_dir = faceVertices[0] - center;
        Vector3 v2_dir = faceVertices[1] - center;
        Vector3 cross = Vector3.Cross(v1_dir, v2_dir);
        
        // Outward direction is from sphere origin (0,0,0) to face center
        Vector3 outward = center.normalized;
        bool isReversed = Vector3.Dot(cross, outward) < 0;

        int[] triangles = new int[faceVertices.Length * 3];
        for (int i = 0; i < faceVertices.Length; i++)
        {
            triangles[i * 3] = 0;
            if (isReversed)
            {
                triangles[i * 3 + 1] = (i + 1) % faceVertices.Length + 1;
                triangles[i * 3 + 2] = i + 1;
            }
            else
            {
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = (i + 1) % faceVertices.Length + 1;
            }
        }

        // Simple UV mapping
        Vector2[] uvs = new Vector2[vertices.Length];
        uvs[0] = new Vector2(0.5f, 0.5f);
        for (int i = 0; i < faceVertices.Length; i++)
        {
            float angle = (float)i / faceVertices.Length * Mathf.PI * 2f;
            uvs[i + 1] = new Vector2(0.5f + Mathf.Cos(angle) * 0.5f, 0.5f + Mathf.Sin(angle) * 0.5f);
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }

#if UNITY_EDITOR
    private void EnsureMeshFolderExists()
    {
        if (!AssetDatabase.IsValidFolder(meshSavePath))
        {
            string[] folders = meshSavePath.Split('/');
            string currentPath = folders[0];
            for (int i = 1; i < folders.Length; i++)
            {
                string nextPath = currentPath + "/" + folders[i];
                if (!AssetDatabase.IsValidFolder(nextPath))
                {
                    AssetDatabase.CreateFolder(currentPath, folders[i]);
                }
                currentPath = nextPath;
            }
        }
    }
#endif
}
