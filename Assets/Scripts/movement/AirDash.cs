using UnityEngine;

public class AirDash : MonoBehaviour
{
    [Header("Dash (Air Only)")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;

    private float dashTimer = 0f;
    private Vector3 dashDirection;

    private BasicMovement core;

    void Start()
    {
        core = GetComponent<BasicMovement>();
    }

    void Update()
    {
        // Active dash
        if (core.isDashing)
        {
            dashTimer -= Time.deltaTime;

            core.moveVelocity = dashDirection * dashSpeed;
            core.verticalVelocity.y = 0f;

            // Dash jump (from original)
            if (core.groundedBuffer > 0f && Input.GetButtonDown("Jump"))
            {
                core.isDashing = false;

                core.verticalVelocity.y = Mathf.Sqrt(core.jumpHeight * -2f * core.gravity);
                core.moveVelocity = dashDirection * dashSpeed;

                core.jumpCount = 1;
                core.preserveDashMomentum = true;
            }

            if (dashTimer <= 0f)
                core.isDashing = false;

            return;
        }

        // Start dash (air only)
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (core.groundedBuffer <= 0f && !core.hasAirDashed)
            {
                core.hasAirDashed = true;
                StartDash();
            }
        }
    }

    private void StartDash()
    {
        core.isDashing = true;
        dashTimer = dashDuration;
        dashDirection = transform.forward;
    }
}
