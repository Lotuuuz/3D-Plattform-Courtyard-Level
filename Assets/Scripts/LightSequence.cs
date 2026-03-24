using UnityEngine;

public class LightSequence : MonoBehaviour
{
    public ParticleSystem lightA;
    public GameObject lightB;

    private void Start()
    {
        // Sørg for at B er av i starten
        if (lightB != null)
            lightB.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Slå av A
            if (lightA != null)
                lightA.Stop();

            // Slå på B
            if (lightB != null)
                lightB.SetActive(true);
        }
    }
}