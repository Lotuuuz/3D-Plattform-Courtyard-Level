using UnityEngine;
using System.Collections;

public class GuidingSequence : MonoBehaviour
{
    public GameObject lightA;
    public GameObject lightB;
    public int AllHeartCollected;

    [Header("Transforms")]
    public Transform pointA;      // Light A 
    public Transform pointB;      // Empty ved portalen
    
    

    
    
 
    




    [Header("Orb Prefab")]
    public GameObject orbPrefab;  // Prefab av orb som skal spawnes

    [Header("Settings")]
    public float travelTime = 6f; // Hvor lang tid orb-en bruker

    private bool triggered = false;
    private GameObject orb;

    private void OnTriggerEnter(Collider other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;

            // Slå av Light A
            lightA.SetActive(false);

            // Spawn orb ved Light A sin posisjon
            orb = Instantiate(orbPrefab, pointA.position, Quaternion.identity);

            // Start flyvningen
            StartCoroutine(FlyOrb());

            
            

        }

        
    }

    private IEnumerator FlyOrb()
    {
        Vector3 start = orb.transform.position;
        Vector3 end = pointB.position;

        Debug.Log("Orb flyr");

        float t = 0f;

        while (t < 1f)
        {
            Debug.Log("Tyven flyr!!!");
            t += Time.deltaTime / travelTime;
            orb.transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        // Fjern orb når den er fremme
        Destroy(orb);
    }
}