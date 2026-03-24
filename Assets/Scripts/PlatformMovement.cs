using UnityEngine;

public class PlatformMovement : MonoBehaviour
{
    public Vector3 LastPosition { get; private set; }
    public Vector3 Delta { get; private set; }

    void Start()
    {
        LastPosition = transform.position;
    }

    void LateUpdate()
    {
        Delta = transform.position - LastPosition;
        LastPosition = transform.position;
    }
}
