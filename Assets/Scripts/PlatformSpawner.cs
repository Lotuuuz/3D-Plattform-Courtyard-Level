using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject[] platformSequence; // plattformer i rekkefølge
    private int currentIndex = 0;

    public void SpawnNextPlatform()
    {
        if (currentIndex >= platformSequence.Length)
        {
            Debug.Log("Ingen flere plattformer i sekvensen.");
            return;
        }

        Instantiate(platformSequence[currentIndex], spawnPoint.position, spawnPoint.rotation);
        currentIndex++;
    }
}
