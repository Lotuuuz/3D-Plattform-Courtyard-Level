using UnityEngine;

public class camControlProto1 : MonoBehaviour
{
    public Transform target;
    public float distance = 6f;
    public float height = 2f;

    [Header("Mouse Sensitivity")]
    public float sensitivityX = 200f;
    public float sensitivityY = 120f;

    public float followSmoothness = 10f;

    private float yaw;
    private float pitch;

    private Vector3 currentPosition;
    private Vector3 smoothVelocity;

    void Start()
    {
        currentPosition = transform.position;
    }

    void LateUpdate()
    {
        // Mouse-only look input
        float lookX = Input.GetAxis("Mouse X") * sensitivityX * Time.deltaTime;
        float lookY = Input.GetAxis("Mouse Y") * sensitivityY * Time.deltaTime;

        // Apply rotation
        yaw += lookX;
        pitch -= lookY;
        pitch = Mathf.Clamp(pitch, -20f, 60f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        // Desired camera position
        Vector3 desiredPos = target.position + rotation * new Vector3(0, height, -distance);

        // Smooth follow
        currentPosition = Vector3.SmoothDamp(
            currentPosition,
            desiredPos,
            ref smoothVelocity,
            1f / followSmoothness
        );

        transform.position = currentPosition;

        // Look at player
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
