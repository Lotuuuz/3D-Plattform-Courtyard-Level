using UnityEngine;

public class HeartManager : MonoBehaviour
{
    [Header("Ground Hearts (6)")]
    public int groundHeartsTotal = 6;
    public int groundHeartsCollected = 0;
    public GameObject staircasePlatforms;

    [Header("All Hearts (40)")]
    public int totalHearts = 40;
    public int collectedHearts = 0;
    public GameObject portal;

    // Kalles av de 6 hjertene på bakkenivå
    public void AddGroundHeart()
    {
        groundHeartsCollected++;
        Debug.Log("Ground heart collected: " + groundHeartsCollected + "/" + groundHeartsTotal);

        if (groundHeartsCollected >= groundHeartsTotal)
        {
            staircasePlatforms.SetActive(true);
            Debug.Log("Staircase activated!");
        }
    }

    // Kalles av alle 40 hjertene
    public void AddHeart()
    {
        collectedHearts++;
        Debug.Log("Heart collected: " + collectedHearts + "/" + totalHearts);

        if (collectedHearts >= totalHearts)
        {
            portal.SetActive(true);
            Debug.Log("Portal activated!");
        }
    }
}



