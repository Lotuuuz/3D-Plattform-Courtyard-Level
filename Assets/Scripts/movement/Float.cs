using UnityEngine;

public class Float : MonoBehaviour
{
    [Header("Float / Glide")]
    public float floatGravity = -12f;
    public float maxFloatTime = 1.2f;

    private float floatTimer = 0f;

    private BasicMovement core;

    void Start()
    {
        core = GetComponent<BasicMovement>();
    }

    void Update()
    {
        // Reset when grounded
        if (core.groundedBuffer > 0f)
        {
            core.isFloating = false;
            floatTimer = 0f;
            return;
        }

        // Float is allowed whenever you're falling
        bool canFloat = core.verticalVelocity.y <= 0f;

        if (canFloat && Input.GetButton("Jump"))
        {
            core.isFloating = true;
        }
        else
        {
            core.isFloating = false;
            floatTimer = 0f;
        }

        if (core.isFloating)
        {
            floatTimer += Time.deltaTime;

            if (floatTimer < maxFloatTime)
            {
                if (core.verticalVelocity.y > 0f)
                    core.verticalVelocity.y = 0f;

                core.verticalVelocity.y = Mathf.Lerp(
                    core.verticalVelocity.y,
                    floatGravity,
                    6f * Time.deltaTime
                );
            }
        }
    }
}
