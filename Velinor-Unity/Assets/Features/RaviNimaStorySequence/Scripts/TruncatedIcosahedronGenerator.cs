using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;

public class TruncatedIcosahedronGenerator : MonoBehaviour
{
    [Header("Settings")]
    public float radius = 5f;
    public float visualInset = 0.05f;
    public string meshSavePath = "Assets/Features/RaviNimaStorySequence/Meshes";
    
    [Header("Materials")]
    public Material faceBaseMaterial;
    public Material faceHighlightMaterial;
    public Material faceVisualMaterial;

    [ContextMenu("Generate Sphere")]
    public void Generate()
    {
        // icosahedron geometry
        float phi = (1f + Mathf.Sqrt(5f)) / 2f;
        List<Vector3> icoVerts = new List<Vector3>
        {
            new Vector3(-1,  phi,  0), new Vector3( 1,  phi,  0), new Vector3(-1, -phi,  0), new Vector3( 1, -phi,  0),
            new Vector3( 0, -1,  phi), new Vector3( 0,  1,  phi), new Vector3( 0, -1, -phi), new Vector3( 0,  1, -phi),
            new Vector3( phi,  0, -1), new Vector3( phi,  0,  1), new Vector3(-phi,  0, -1), new Vector3(-phi,  0,  1)
        };

        for (int i = 0; i < icoVerts.Count; i++) icoVerts[i] = icoVerts[i].normalized * radius;

        int[] icoTris = new int[]
        {
            0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11,
            1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
            3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9,
            4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
        };

        // truncation
        Dictionary<(int, int), (int, int)> edgeToVertIndices = new Dictionary<(int, int), (int, int)>();
        List<Vector3> truncVerts = new List<Vector3>();

        for (int i = 0; i < icoTris.Length; i += 3)
        {
            AddEdge(icoTris[i], icoTris[i+1], icoVerts, edgeToVertIndices, truncVerts);
            AddEdge(icoTris[i+1], icoTris[i+2], icoVerts, edgeToVertIndices, truncVerts);
            AddEdge(icoTris[i+2], icoTris[i], icoVerts, edgeToVertIndices, truncVerts);
        }

        // Clean up existing children
        while (transform.childCount > 0)
        {
            DestroyImmediate(transform.GetChild(0).gameObject);
        }

        int faceCount = 0;

        // Pentagons
        for (int v = 0; v < icoVerts.Count; v++)
        {
            List<int> faceVerts = GetVertsAroundIcoVert(v, icoTris, edgeToVertIndices);
            CreateFaceGameObject(faceVerts, truncVerts, "Face_" + faceCount.ToString("D2"), faceCount, MemorySphereFace.FaceType.Pentagon);
            faceCount++;
        }

        // Hexagons
        for (int f = 0; f < icoTris.Length; f += 3)
        {
            List<int> faceVerts = GetVertsForIcoFace(icoTris[f], icoTris[f+1], icoTris[f+2], edgeToVertIndices);
            CreateFaceGameObject(faceVerts, truncVerts, "Face_" + faceCount.ToString("D2"), faceCount, MemorySphereFace.FaceType.Hexagon);
            faceCount++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log("Sphere Generated: 32 faces created.");
    }

    private void AddEdge(int v1, int v2, List<Vector3> icoVerts, Dictionary<(int, int), (int, int)> dict, List<Vector3> truncVerts)
    {
        var key = v1 < v2 ? (v1, v2) : (v2, v1);
        if (dict.ContainsKey(key)) return;

        Vector3 p1 = icoVerts[v1];
        Vector3 p2 = icoVerts[v2];

        int idx1 = truncVerts.Count;
        truncVerts.Add(Vector3.Lerp(p1, p2, 1f/3f));
        int idx2 = truncVerts.Count;
        truncVerts.Add(Vector3.Lerp(p1, p2, 2f/3f));

        dict[key] = (v1 < v2) ? (idx1, idx2) : (idx2, idx1);
    }

    private List<int> GetVertsAroundIcoVert(int v, int[] icoTris, Dictionary<(int, int), (int, int)> dict)
    {
        List<int> neighbors = new List<int>();
        for (int i = 0; i < icoTris.Length; i += 3)
        {
            if (icoTris[i] == v) { neighbors.Add(icoTris[i+1]); neighbors.Add(icoTris[i+2]); }
            else if (icoTris[i+1] == v) { neighbors.Add(icoTris[i]); neighbors.Add(icoTris[i+2]); }
            else if (icoTris[i+2] == v) { neighbors.Add(icoTris[i]); neighbors.Add(icoTris[i+1]); }
        }
        neighbors = neighbors.Distinct().ToList();

        List<int> sortedNeighbors = new List<int>();
        int current = neighbors[0];
        sortedNeighbors.Add(current);
        while (sortedNeighbors.Count < neighbors.Count)
        {
            int next = -1;
            for (int i = 0; i < icoTris.Length; i += 3)
            {
                int[] t = { icoTris[i], icoTris[i+1], icoTris[i+2] };
                if (t.Contains(v) && t.Contains(current))
                {
                    int other = t.First(x => x != v && x != current);
                    if (neighbors.Contains(other) && !sortedNeighbors.Contains(other))
                    {
                        next = other;
                        break;
                    }
                }
            }
            if (next == -1) break;
            sortedNeighbors.Add(next);
            current = next;
        }

        List<int> result = new List<int>();
        foreach (int n in sortedNeighbors)
        {
            var key = v < n ? (v, n) : (n, v);
            var pair = dict[key];
            result.Add(v < n ? pair.Item1 : pair.Item2);
        }
        return result;
    }

    private List<int> GetVertsForIcoFace(int v1, int v2, int v3, Dictionary<(int, int), (int, int)> dict)
    {
        List<int> result = new List<int>();
        result.Add(GetEdgeVert(v1, v2, dict));
        result.Add(GetEdgeVert(v2, v1, dict));
        result.Add(GetEdgeVert(v2, v3, dict));
        result.Add(GetEdgeVert(v3, v2, dict));
        result.Add(GetEdgeVert(v3, v1, dict));
        result.Add(GetEdgeVert(v1, v3, dict));
        return result;
    }

    private int GetEdgeVert(int from, int to, Dictionary<(int, int), (int, int)> dict)
    {
        var key = from < to ? (from, to) : (to, from);
        var pair = dict[key];
        return from < to ? pair.Item1 : pair.Item2;
    }

    private void CreateFaceGameObject(List<int> vertIndices, List<Vector3> allVerts, string name, int id, MemorySphereFace.FaceType type)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(transform);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;

        MeshFilter mf = go.AddComponent<MeshFilter>();
        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        MeshCollider mc = go.AddComponent<MeshCollider>();
        MemorySphereFace faceComp = go.AddComponent<MemorySphereFace>();

        Mesh mesh = CreatePolygonMesh(vertIndices, allVerts, name + "_Mesh");
        mf.sharedMesh = mesh;
        mc.sharedMesh = mesh;
        
        faceComp.Initialize(id, type, faceBaseMaterial, faceHighlightMaterial);

        GameObject visualGo = new GameObject("FaceVisual");
        visualGo.transform.SetParent(go.transform);
        visualGo.transform.localPosition = Vector3.zero;
        visualGo.transform.localRotation = Quaternion.identity;
        
        MeshFilter vmf = visualGo.AddComponent<MeshFilter>();
        MeshRenderer vmr = visualGo.AddComponent<MeshRenderer>();
        
        Mesh vMesh = CreatePolygonMesh(vertIndices, allVerts, name + "_VisualMesh", visualInset);
        vmf.sharedMesh = vMesh;
        vmr.sharedMaterial = faceVisualMaterial;
        
        faceComp.visualMeshFilter = vmf;
        faceComp.visualRenderer = vmr;

        if (!AssetDatabase.IsValidFolder(meshSavePath))
        {
            string[] folders = meshSavePath.Split('/');
            string currentPath = folders[0];
            for (int i = 1; i < folders.Length; i++)
            {
                if (!AssetDatabase.IsValidFolder(currentPath + "/" + folders[i]))
                {
                    AssetDatabase.CreateFolder(currentPath, folders[i]);
                }
                currentPath += "/" + folders[i];
            }
            AssetDatabase.Refresh();
        }
        AssetDatabase.CreateAsset(mesh, meshSavePath + "/" + mesh.name + ".asset");
        AssetDatabase.CreateAsset(vMesh, meshSavePath + "/" + vMesh.name + ".asset");
    }

    private Mesh CreatePolygonMesh(List<int> vertIndices, List<Vector3> allVerts, string meshName, float inset = 0f)
    {
        Mesh mesh = new Mesh();
        mesh.name = meshName;

        Vector3 center = Vector3.zero;
        foreach (int idx in vertIndices) center += allVerts[idx];
        center /= vertIndices.Count;

        Vector3[] vertices = new Vector3[vertIndices.Count + 1];
        vertices[0] = center * (1f - inset);
        for (int i = 0; i < vertIndices.Count; i++)
        {
            Vector3 v = allVerts[vertIndices[i]];
            if (inset > 0)
            {
                v = Vector3.Lerp(v, center, inset);
            }
            vertices[i + 1] = v;
        }

        int[] triangles = new int[vertIndices.Count * 3];
        for (int i = 0; i < vertIndices.Count; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = (i + 1) % vertIndices.Count + 1;
        }

        Vector2[] uvs = new Vector2[vertices.Length];
        uvs[0] = new Vector2(0.5f, 0.5f);
        for (int i = 0; i < vertIndices.Count; i++)
        {
            float angle = (float)i / vertIndices.Count * Mathf.PI * 2f;
            uvs[i + 1] = new Vector2(0.5f + Mathf.Cos(angle) * 0.5f, 0.5f + Mathf.Sin(angle) * 0.5f);
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}
