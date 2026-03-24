using UnityEngine;

public class LavaStartTrigger : MonoBehaviour
{
    public LavaController lava;
    public GameObject LavaRockPlatform;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entered lava trigger: " + other.name);

        if (!other.CompareTag("Player"))
            return;

        // Sjekk om spilleren har nådd checkpoint
        if (!Checkpoint.checkpointReached)
        {
            Debug.Log("Lava NOT activated: checkpoint not reached yet");
            return;
        }

        // Aktiver plattformen
        if (LavaRockPlatform != null)
        {
            LavaRockPlatform.SetActive(true);
            Debug.Log("Activated platform: " + LavaRockPlatform.name);
        }

        lava.gameObject.SetActive(true);
        // Aktiver lavaen
        lava.ActivateLava();
        Debug.Log("Lava ACTIVATED!");
    }
}