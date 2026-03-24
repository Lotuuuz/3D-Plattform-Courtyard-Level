using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public static bool checkpointReached = false;
    [Header("Farger")]
    [SerializeField] private Color inactiveColor = Color.red;
    [SerializeField] private Color activeColor = Color.green;

    [Header("Lava")]
    public LavaController lava; 

    private Renderer rend;
    private bool isActive = false;

    private void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = inactiveColor;
    }
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Checkpoint trigger hit by: " + other.name);

        if (!other.CompareTag("Player")) return;
        if (isActive) return;

        Debug.Log("Checkpoint ACTIVATED");
        isActive = true;

        // endre farge 
        rend.material.color = activeColor; 

        //opdater checkpoint manager 

        CheckpointManager.lastCheckpoint = transform.position;
        CheckpointManager.hasCheckpoint = true;
        checkpointReached = true;

        //få lavaen til å stige
        if (lava != null)
            lava.RaiseLava();
    }


}
