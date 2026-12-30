using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public abstract class MemorySphereMechanism : MonoBehaviour
{
    public abstract void OnDrag(Vector2 delta);
    public abstract void OnRelease();
    public abstract void Initialize(float edgeLength);
    public abstract string GetActiveWord(Vector3 outwardNormal);
}

public class DodecahedronMechanism : MemorySphereMechanism
{
    public float tumbleSensitivity = 0.5f;
    public float snapSpeed = 10f;
    public float doubleTapThreshold = 0.3f;
    public Transform snapTargetOverride;

    private bool isSnapping = false;
    private float lastTapTime = -10f;
    private List<Quaternion> symmetryRotations;
    private Quaternion restRotation;

    public override void Initialize(float edgeLength)
    {
        restRotation = transform.localRotation;
        symmetryRotations = new List<Quaternion>();

        float phi = (1f + Mathf.Sqrt(5f)) / 2f;
        float tiltAngle = Mathf.Atan(2f) * Mathf.Rad2Deg;

        List<Quaternion> baseFaceOrientations = new List<Quaternion>();
        baseFaceOrientations.Add(Quaternion.identity); // Top
        for (int i = 0; i < 5; i++)
            baseFaceOrientations.Add(Quaternion.Euler(tiltAngle, i * 72f, 0f));
        for (int i = 0; i < 5; i++)
            baseFaceOrientations.Add(Quaternion.Euler(180f - tiltAngle, i * 72f + 36f, 0f));
        baseFaceOrientations.Add(Quaternion.Euler(180f, 0f, 0f));

        foreach (var faceRot in baseFaceOrientations)
        {
            for (int twist = 0; twist < 5; twist++)
            {
                symmetryRotations.Add(faceRot * Quaternion.Euler(0, twist * 72f, 0));
            }
        }
    }

    public override void OnDrag(Vector2 delta)
    {
        if (isSnapping) return;
        transform.Rotate(Vector3.up, -delta.x * tumbleSensitivity, Space.World);
        transform.Rotate(Vector3.right, delta.y * tumbleSensitivity, Space.World);
    }

    public override void OnRelease()
    {
        if (!gameObject.activeInHierarchy) return;

        if (Time.time - lastTapTime < doubleTapThreshold)
        {
            OnDoubleTap();
        }
        else
        {
            StartCoroutine(SnapToNearestOrientation());
        }
        lastTapTime = Time.time;
    }

    public override string GetActiveWord(Vector3 outwardNormal)
    {
        Transform face = GetOutwardFace(outwardNormal);
        string word = face != null ? GetWordOnFace(face) : "BLANK";
        Debug.Log($"[Mechanism] GetActiveWord requested with Normal {outwardNormal}. Found Face: {(face != null ? face.name : "null")}, Word: {word}");
        return word;
    }

    private void OnDoubleTap()
    {
        Vector3 targetNormal = snapTargetOverride != null ? snapTargetOverride.up : transform.parent.up;
        Transform bestFace = GetOutwardFace(targetNormal);

        if (bestFace != null)
        {
            string word = GetWordOnFace(bestFace);
            Debug.Log($"Double Tapped Word: {word} on {bestFace.name}");
        }
    }

    private Transform GetOutwardFace(Vector3 targetNormal)
    {
        Transform bestFace = null;
        float maxDot = -1;

        foreach (Transform child in transform)
        {
            // 'child.up' is the face's outward normal in World Space
            float dot = Vector3.Dot(child.up, targetNormal);
            if (dot > maxDot)
            {
                maxDot = dot;
                bestFace = child;
            }
        }
        return bestFace;
    }

    private string GetWordOnFace(Transform face)
    {
        TMPro.TextMeshPro tmp = face.GetComponentInChildren<TMPro.TextMeshPro>();
        return tmp != null ? tmp.text : "BLANK";
    }

    private IEnumerator SnapToNearestOrientation()
    {
        isSnapping = true;
        
        if (symmetryRotations == null || symmetryRotations.Count == 0)
        {
            Initialize(1.0f);
        }

        Quaternion currentLocal = transform.localRotation;
        Quaternion bestRotation = currentLocal;
        float minAngle = float.MaxValue;

        foreach (var symmetry in symmetryRotations)
        {
            Quaternion candidate = restRotation * symmetry;
            float angle = Quaternion.Angle(currentLocal, candidate);
            if (angle < minAngle)
            {
                minAngle = angle;
                bestRotation = candidate;
            }
        }

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * snapSpeed;
            transform.localRotation = Quaternion.Slerp(currentLocal, bestRotation, t);
            yield return null;
        }

        transform.localRotation = bestRotation;
        isSnapping = false;

        Vector3 targetNormal = snapTargetOverride != null ? snapTargetOverride.up : transform.parent.up;
        Transform top = GetOutwardFace(targetNormal);
        if (top != null)
        {
            Debug.Log($"Snapped to Face: {top.name}, Word: {GetWordOnFace(top)}");
        }
    }
}

public class HexagonalPyramidMechanism : MemorySphereMechanism
{
    public float rotationSensitivity = 1.0f;
    public float snapAngle = 60f;
    public float snapSpeed = 10f;
    
    private bool isSnapping = false;
    private Quaternion restRotation;

    public override void Initialize(float edgeLength)
    {
        restRotation = transform.localRotation;
    }

    public override void OnDrag(Vector2 delta)
    {
        if (isSnapping) return;
        float rotation = -delta.x * rotationSensitivity;
        transform.Rotate(Vector3.up, rotation, Space.Self);
    }

    public override void OnRelease()
    {
        if (gameObject.activeInHierarchy)
            StartCoroutine(SnapToAngle());
    }

    public override string GetActiveWord(Vector3 outwardNormal)
    {
        return "";
    }

    private IEnumerator SnapToAngle()
    {
        isSnapping = true;
        
        Quaternion currentLocal = transform.localRotation;
        Quaternion relative = Quaternion.Inverse(restRotation) * currentLocal;
        
        float currentY = relative.eulerAngles.y;
        float targetY = Mathf.Round(currentY / snapAngle) * snapAngle;
        
        Quaternion targetRelative = Quaternion.Euler(0, targetY, 0);
        Quaternion targetRot = restRotation * targetRelative;

        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime * snapSpeed;
            transform.localRotation = Quaternion.Slerp(currentLocal, targetRot, t);
            yield return null;
        }
        
        transform.localRotation = targetRot;
        isSnapping = false;
    }
}