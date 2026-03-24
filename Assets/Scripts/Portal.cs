using UnityEngine;

public class Portal : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HeartManager gm = FindObjectOfType<HeartManager>();

            if (gm.collectedHearts == gm.totalHearts)
            {
                Debug.Log("Alle hjerter samlet! Level complete!");
                // Last neste scene, spill animasjon, osv.
            }
            else
            {
                Debug.Log("Du mangler hjerter!");
            }
        }
    }
}