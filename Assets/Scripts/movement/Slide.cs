using UnityEngine;

public class Slide : MonoBehaviour
{
    [Header("Slide (Ground Dash Replacement)")]
    public float slideSpeed = 14f;
    public float slideDuration = 0.35f;
    public float longJumpHeightMultiplier = 0.6f;

    private float slideTimer = 0f;
    private Vector3 slideDirection;

    private BasicMovement core;

    void Start()
    {
        core = GetComponent<BasicMovement>();
    }

    void Update()
    {
        // Active slide
        if (core.isSliding)
        {
            slideTimer -= Time.deltaTime;

            core.moveVelocity = slideDirection * slideSpeed;
            core.verticalVelocity.y = 0f;

            // Long jump from slide (original logic)
            if (Input.GetButtonDown("Jump"))
            {
                core.isSliding = false;

                core.verticalVelocity.y = Mathf.Sqrt(core.jumpHeight * longJumpHeightMultiplier * -2f * core.gravity);
                core.moveVelocity = slideDirection * slideSpeed;

                core.jumpCount = 0;
                core.preserveDashMomentum = false;
            }

            if (slideTimer <= 0f)
                core.isSliding = false;

            return;
        }

        // Start slide (ground only)
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            if (core.groundedBuffer > 0f)
            {
                StartSlide();
            }
        }
    }

    private void StartSlide()
    {
        core.isSliding = true;
        slideTimer = slideDuration;

        Vector3 inputDir = core.GetCameraRelativeInput();
        slideDirection = inputDir.magnitude > 0.1f ? inputDir : transform.forward;
    }
}
