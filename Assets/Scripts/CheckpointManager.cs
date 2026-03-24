using UnityEngine;

public class CheckpointManager : MonoBehaviour
{
    public static bool hasCheckpoint = false;
    public static Vector3 lastCheckpoint; 
    

    private void Awake()
    {
        // If no checkpoint has been set yet, use the player's starting position
        if (lastCheckpoint == Vector3.zero)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            lastCheckpoint = player.transform.position;
        }
    }



}
