using UnityEngine;

public class LavaController : MonoBehaviour
{
    [Header("Lava Settings")]
    public bool isActive = false;
    public float riseAmountPerCheckpoint = 2f;

    public void ActivateLava()
    {
        isActive = true;
        Debug.Log("Lava ACTIVATED");
    }

    public void RaiseLava()
    {
        if (!isActive) return;

        Vector3 pos = transform.position;
        pos.y += riseAmountPerCheckpoint;
        transform.position = pos;

        Debug.Log("Lava RAISED to: " + pos.y);
    }
}
