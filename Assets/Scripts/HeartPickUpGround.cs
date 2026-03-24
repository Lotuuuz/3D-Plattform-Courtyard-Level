using System.Collections;
using UnityEngine;

public class HeartPickUpGround : MonoBehaviour
{
    [SerializeField] private float floatAmplitude = 0.5f;
    [SerializeField] private float floatSpeed = 2f;
    [SerializeField] private GameObject pickupEffect;

    public HeartManager heartManager; // 

    private Vector3 startPos;
    private bool isCollecting = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isCollecting)
            return;

        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatAmplitude;
        transform.position = new Vector3(startPos.x, newY, startPos.z);

        transform.Rotate(0, 50f * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
       
        if (!other.CompareTag("Player")) return;

        
        GameObject.FindAnyObjectByType<GameManager>().AddScore(1);

        // tell for trappen (6 hjerter)
        if (heartManager != null)
        {
            Debug.Log("HeartManager reference is: " + heartManager);
            heartManager.AddGroundHeart();   //teller hjertene på bakke nivå
            heartManager.AddHeart();   //teller totale hjerter
        }
        Debug.Log("GROUND HEART TRIGGERED by: " + other.name);
        StartCoroutine(CollectAndDisappear());
    }

    private IEnumerator CollectAndDisappear()
    {
        isCollecting = true;

        if (pickupEffect != null)
            Instantiate(pickupEffect, transform.position, Quaternion.identity);

        Transform mesh = transform.Find("HumanHeart");
        Vector3 startScale = mesh.localScale;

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
