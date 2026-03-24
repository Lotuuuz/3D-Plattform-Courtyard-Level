using UnityEngine;

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("KillZone triggered by: " + other.name);

        if (!other.CompareTag("Player")) return;

        PlayerHealth hp = other.GetComponent<PlayerHealth>();
        if (hp != null)
        {
            Debug.Log("PlayerHealth found, applying damage");
            hp.TakeDamage();
        }
        else
        {
            Debug.LogWarning("Player entered KillZone but has NO PlayerHealth component!");
        }
    }
}