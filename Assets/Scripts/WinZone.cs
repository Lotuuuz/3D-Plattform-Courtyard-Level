
using UnityEngine;

public class WinZone : MonoBehaviour
{
    public GameObject winScreenUI;   // Assign your WinScreenPanel here



    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Time.timeScale = 0f;
        winScreenUI.SetActive(true);

        CheckpointManager.hasCheckpoint = false;
        CheckpointManager.lastCheckpoint = Vector3.zero;

    }
}
