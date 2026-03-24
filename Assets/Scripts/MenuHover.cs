using UnityEngine;
using TMPro;

public class MenuHover : MonoBehaviour
{
    private TMP_Text text;

    [SerializeField] private Color hoverColor = Color.yellow;
    private Color originalColor;

    private void Awake()
    {
        text = GetComponent<TMP_Text>();
        originalColor = text.color;   // bruker fargen du allerede har
    }

    public void OnHoverEnter()
    {
        text.color = hoverColor;
    }

    public void OnHoverExit()
    {
        text.color = originalColor;
    }
}