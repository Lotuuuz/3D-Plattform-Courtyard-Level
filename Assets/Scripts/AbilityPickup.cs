using UnityEngine;

public class AbilityPickup : MonoBehaviour
{
    public enum AbilityType { DoubleJump, Dash, Slide, Float }
    public AbilityType ability;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerAbilities abilities = other.GetComponent<PlayerAbilities>();

        switch (ability)
        {
            case AbilityType.DoubleJump:
                abilities.canDoubleJump = true;
                other.GetComponent<DoubleJump>().enabled = true;
                break;

            case AbilityType.Dash:
                abilities.canDash = true;
                other.GetComponent<AirDash>().enabled = true;
                break;

            case AbilityType.Slide:
                abilities.canSlide = true;
                other.GetComponent<Slide>().enabled = true;
                break;

            case AbilityType.Float:
                abilities.canFloat = true;
                other.GetComponent<Float>().enabled = true;
                break;
        }

        Destroy(gameObject); // remove pickup
    }
}
