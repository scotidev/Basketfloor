using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform objectToFollow;
    public Vector3 offset;
    
    void Start()
    {
        offset = this.transform.position - objectToFollow.position;
    }

    void Update()
    {
        this.transform.position = objectToFollow.transform.position + offset;
    }
}
