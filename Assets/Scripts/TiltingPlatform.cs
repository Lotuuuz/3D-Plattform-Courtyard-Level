using UnityEngine;

public class TiltingPlatform : MonoBehaviour
{
    public float tiltAmount = 15f;        // Hvor mye plattformen skal vippe
    public float tiltSpeed = 3f;          // Hvor raskt den vipper
    public float returnSpeed = 2f;        // Hvor raskt den går tilbake

    private Quaternion originalRotation;
    private Quaternion targetRotation;
    private bool playerOnPlatform = false;

    void Start()
    {
        originalRotation = transform.rotation;
        targetRotation = originalRotation;
    }

    void Update()
    {
        // Smooth rotasjon mot targetRotation
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * (playerOnPlatform ? tiltSpeed : returnSpeed));
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerOnPlatform = true;

            // Finn hvilken side spilleren landet på
            Vector3 localPoint = transform.InverseTransformPoint(collision.contacts[0].point);

            // Hvis spilleren lander på høyre side → tilt høyre, venstre side → tilt venstre
            float direction = Mathf.Sign(localPoint.x);

            targetRotation = originalRotation * Quaternion.Euler(0f, 0f, -direction * tiltAmount);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        Debug.Log("Collision with: " + collision.collider.name);

        if (collision.collider.CompareTag("Player"))
        {
            Debug.Log("Player detected!");
            playerOnPlatform = true;

            Vector3 localPoint = transform.InverseTransformPoint(collision.contacts[0].point);
            float direction = Mathf.Sign(localPoint.x);

            targetRotation = originalRotation * Quaternion.Euler(0f, 0f, -direction * tiltAmount);
        }
    }
}