using UnityEngine;

public class PlatformTrigger : MonoBehaviour
{
    public PlatformSpawner spawner;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.SpawnNextPlatform();
            // Hvis du vil at triggeren bare skal brukes én gang:
            // Destroy(gameObject);
        }
    }
}
