using UnityEngine;

public class DodecahedronBuilder : MonoBehaviour
{
    [Tooltip("Length of each edge of the pentagon faces")]
    public float edgeLength = 1.0f;

    [Tooltip("Optional default material (assign a URP Lit/Unlit material so it isn't magenta)")]
    public Material defaultFaceMaterial;

    [Tooltip("Optional per-face materials (12 total)")]
    public Material[] faceMaterials;

    [ContextMenu("Build Dodecahedron")]
    public void Build()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }

        Mesh pentagonMesh = CreatePentagonMesh(edgeLength);

        float inradius = 1.11351636f * edgeLength;
        float tiltAngle = 63.4349488f; // arctan(2) in degrees

        // 1. Top Face
        Quaternion topRot = Quaternion.Euler(0f, 180f, 0f);
        CreateFace("Face_00_Top", pentagonMesh, Vector3.up, topRot, inradius, 0);

        // 2. Upper Ring
        for (int i = 0; i < 5; i++)
        {
            float yaw = i * 72f;
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(tiltAngle, 0f, 0f);
            Vector3 normal = rot * Vector3.up;
            CreateFace($"Face_{i + 1:00}_Upper", pentagonMesh, normal, rot, inradius, i + 1);
        }

        // 3. Lower Ring
        for (int i = 0; i < 5; i++)
        {
            float yaw = (i * 72f) + 36f;
            Quaternion rot = Quaternion.Euler(0f, yaw, 0f)
                           * Quaternion.Euler(180f - tiltAngle, 0f, 0f)
                           * Quaternion.Euler(0f, 180f, 0f);
            Vector3 normal = rot * Vector3.up;
            CreateFace($"Face_{i + 6:00}_Lower", pentagonMesh, normal, rot, inradius, i + 6);
        }

        // 4. Bottom Face
        Quaternion bottomRot = Quaternion.Euler(0f, 36f, 0f) * Quaternion.Euler(180f, 0f, 0f);
        CreateFace("Face_11_Bottom", pentagonMesh, Vector3.down, bottomRot, inradius, 11);
    }

    private void CreateFace(string faceName, Mesh mesh, Vector3 normal, Quaternion rotation, float distance, int index)
    {
        GameObject face = new GameObject(faceName);
        face.transform.SetParent(transform, false);
        face.transform.localPosition = normal * distance;
        face.transform.localRotation = rotation;

        MeshFilter mf = face.AddComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        MeshRenderer mr = face.AddComponent<MeshRenderer>();
        if (faceMaterials != null && index < faceMaterials.Length && faceMaterials[index] != null)
        {
            mr.sharedMaterial = faceMaterials[index];
            // Force Opaque setup
            mr.sharedMaterial.SetFloat("_Surface", 0.0f);
            mr.sharedMaterial.SetInt("_ZWrite", 1);
            mr.sharedMaterial.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry;
        }
        else if (defaultFaceMaterial != null)
        {
            mr.sharedMaterial = defaultFaceMaterial;
        }

        MeshCollider mc = face.AddComponent<MeshCollider>();
        mc.sharedMesh = mesh;
    }

    private Mesh CreatePentagonMesh(float sideLength)
    {
        Mesh mesh = new Mesh { name = "ExactPentagon" };

        float circumradius = sideLength / (2f * Mathf.Sin(36f * Mathf.Deg2Rad));

        Vector3[] vertices = new Vector3[6];
        Vector2[] uvs = new Vector2[6];

        vertices[0] = Vector3.zero;
        uvs[0] = new Vector2(0.5f, 0.5f);

        // Vertex 1 at +Z (90 deg), flat edge at -Z (270 deg)
        for (int i = 0; i < 5; i++)
        {
            float angleRad = (90f + i * 72f) * Mathf.Deg2Rad;
            float x = Mathf.Cos(angleRad) * circumradius;
            float z = Mathf.Sin(angleRad) * circumradius;

            vertices[i + 1] = new Vector3(x, 0f, z);
            uvs[i + 1] = new Vector2(
                0.5f + (x / (2f * circumradius)),
                0.5f + (z / (2f * circumradius))
            );
        }

        int[] triangles = new int[]
        {
            0, 1, 2,
            0, 2, 3,
            0, 3, 4,
            0, 4, 5,
            0, 5, 1
        };

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}
