using UnityEngine;

public class DoubleJump : MonoBehaviour
{
    private BasicMovement core;

    void Start()
    {
        core = GetComponent<BasicMovement>();
    }

    void Update()
    {
        if (core.groundedBuffer > 0f) return;
        if (core.isDashing || core.isSliding) return;

        if (Input.GetButtonDown("Jump") && core.jumpCount < core.maxJumps)
        {
            core.verticalVelocity.y = Mathf.Sqrt(core.airJumpHeight * -2f * core.gravity);
            core.jumpCount++;
        }
    }
}
