using System.Collections;
using UnityEngine;

public class CollectibleScript : MonoBehaviour


{
    [SerializeField] private float floatAmplitude = 0.5f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private GameObject pickupEffect;

    private Vector3 startPos;
    private bool isCollecting = false;
    public HeartManager heartManager; //variabel for HeartManager

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isCollecting)
            return;

        // Opp og ned-bevegelse
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);

        // Rotasjon
        transform.Rotate(0, 50f * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        // teller score
        FindObjectOfType<GameManager>().AddScore(1);

        // teller for totale hjerter (40)
        if (heartManager != null)
        {
            heartManager.AddHeart();
        }
        Debug.Log("HeartManager reference is: " + heartManager);
        StartCoroutine(CollectAndDisappear());
    }
    private IEnumerator CollectAndDisappear()
    {
        isCollecting = true;

        // spill partikkel-effekt
        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        // finn pick up (HumanHeart)
        Transform mesh = transform.Find("HumanHeart");
        Vector3 startScale = mesh.localScale;

        // shrink-to-nothing effekt
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * 4f;

            mesh.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        Destroy(gameObject);
    }
}









