using UnityEngine;

public class MemorySphereConnection : MonoBehaviour
{
    public string connectionId;
    public int faceA_Id;
    public int faceB_Id;
    public bool isBlocked = true;

    public void Initialize(string id, int a, int b)
    {
        connectionId = id;
        faceA_Id = a;
        faceB_Id = b;
    }
}
