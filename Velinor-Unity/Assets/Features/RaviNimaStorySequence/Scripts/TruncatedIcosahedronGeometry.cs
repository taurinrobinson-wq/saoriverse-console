using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public static class TruncatedIcosahedronGeometry
{
    public struct FaceData
    {
        public int id;
        public MemorySphereFace.FaceType type;
        public Vector3 center;
        public Vector3 normal;
        public Vector3[] vertices;
        public int[] adjacentFaceIds;
    }

    public static FaceData[] Generate(float edgeLength)
    {
        float phi = (1f + Mathf.Sqrt(5f)) / 2f;
        // For a truncated icosahedron with edge length 'a' derived from an icosahedron with edge length 'L':
        // a = L / 3. 
        // Our base icosahedron vertices are (0, 1, phi) * scale.
        // The edge length L of this base icosahedron is 2 * scale.
        // So a = 2 * scale / 3 => scale = 1.5 * a.
        float scale = 1.5f * edgeLength;

        // 12 Icosahedron vertices
        Vector3[] icoVerts = new Vector3[]
        {
            new Vector3(-1,  phi,  0) * scale, new Vector3( 1,  phi,  0) * scale, 
            new Vector3(-1, -phi,  0) * scale, new Vector3( 1, -phi,  0) * scale,
            new Vector3( 0, -1,  phi) * scale, new Vector3( 0,  1,  phi) * scale, 
            new Vector3( 0, -1, -phi) * scale, new Vector3( 0,  1, -phi) * scale,
            new Vector3( phi,  0, -1) * scale, new Vector3( phi,  0,  1) * scale, 
            new Vector3(-phi,  0, -1) * scale, new Vector3(-phi,  0,  1) * scale
        };

        // 20 Icosahedron faces (triangles)
        int[] icoTris = new int[]
        {
            0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11,
            1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
            3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9,
            4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
        };

        // Map edges to their truncated vertex indices
        // Key: (min(v1, v2), max(v1, v2)), Value: (index of vert near v1, index of vert near v2)
        Dictionary<(int, int), (int, int)> edgeToVertIndices = new Dictionary<(int, int), (int, int)>();
        List<Vector3> truncVerts = new List<Vector3>();

        for (int i = 0; i < icoTris.Length; i += 3)
        {
            AddEdge(icoTris[i], icoTris[i+1], icoVerts, edgeToVertIndices, truncVerts);
            AddEdge(icoTris[i+1], icoTris[i+2], icoVerts, edgeToVertIndices, truncVerts);
            AddEdge(icoTris[i+2], icoTris[i], icoVerts, edgeToVertIndices, truncVerts);
        }

        FaceData[] faces = new FaceData[32];
        
        // 12 Pentagons (at ico vertices)
        for (int v = 0; v < 12; v++)
        {
            List<int> vertIndices = GetVertsAroundIcoVert(v, icoTris, edgeToVertIndices);
            Vector3[] vPos = vertIndices.Select(idx => truncVerts[idx]).ToArray();
            Vector3 center = Vector3.zero;
            foreach (var p in vPos) center += p;
            center /= vPos.Length;

            faces[v] = new FaceData
            {
                id = v,
                type = MemorySphereFace.FaceType.Pentagon,
                vertices = vPos,
                center = center,
                normal = center.normalized,
                adjacentFaceIds = new int[5] // Will fill later
            };
        }

        // 20 Hexagons (at ico faces)
        for (int f = 0; f < 20; f++)
        {
            int i = f * 3;
            List<int> vertIndices = GetVertsForIcoFace(icoTris[i], icoTris[i+1], icoTris[i+2], edgeToVertIndices);
            Vector3[] vPos = vertIndices.Select(idx => truncVerts[idx]).ToArray();
            Vector3 center = Vector3.zero;
            foreach (var p in vPos) center += p;
            center /= vPos.Length;

            faces[12 + f] = new FaceData
            {
                id = 12 + f,
                type = MemorySphereFace.FaceType.Hexagon,
                vertices = vPos,
                center = center,
                normal = center.normalized,
                adjacentFaceIds = new int[6] // Will fill later
            };
        }

        // Adjacency
        // Each edge in the truncated icosahedron is shared by exactly two faces.
        // We can find adjacencies by checking which faces share vertices.
        // In a truncated icosahedron, two faces are adjacent if they share 2 vertices (an edge).
        for (int i = 0; i < 32; i++)
        {
            List<int> adj = new List<int>();
            for (int j = 0; j < 32; j++)
            {
                if (i == j) continue;
                int sharedCount = 0;
                // Check how many vertices are "nearly" the same (precision)
                foreach (var v1 in faces[i].vertices)
                {
                    foreach (var v2 in faces[j].vertices)
                    {
                        if (Vector3.Distance(v1, v2) < 0.001f * edgeLength)
                        {
                            sharedCount++;
                            break;
                        }
                    }
                }

                if (sharedCount >= 2)
                {
                    adj.Add(j);
                }
            }
            faces[i].adjacentFaceIds = adj.ToArray();
        }

        return faces;
    }

    private static void AddEdge(int v1, int v2, Vector3[] icoVerts, Dictionary<(int, int), (int, int)> dict, List<Vector3> truncVerts)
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

    private static List<int> GetVertsAroundIcoVert(int v, int[] icoTris, Dictionary<(int, int), (int, int)> dict)
    {
        List<int> neighbors = new List<int>();
        for (int i = 0; i < icoTris.Length; i += 3)
        {
            if (icoTris[i] == v) { neighbors.Add(icoTris[i+1]); neighbors.Add(icoTris[i+2]); }
            else if (icoTris[i+1] == v) { neighbors.Add(icoTris[i]); neighbors.Add(icoTris[i+2]); }
            else if (icoTris[i+2] == v) { neighbors.Add(icoTris[i]); neighbors.Add(icoTris[i+1]); }
        }
        neighbors = neighbors.Distinct().ToList();

        // Sort neighbors to maintain winding order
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

    private static List<int> GetVertsForIcoFace(int v1, int v2, int v3, Dictionary<(int, int), (int, int)> dict)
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

    private static int GetEdgeVert(int from, int to, Dictionary<(int, int), (int, int)> dict)
    {
        var key = from < to ? (from, to) : (to, from);
        var pair = dict[key];
        return from < to ? pair.Item1 : pair.Item2;
    }
}
