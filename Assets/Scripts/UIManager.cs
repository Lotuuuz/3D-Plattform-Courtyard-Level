using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TMP_Text heartCounterText;

    private void Awake()
    {
        if (Instance == null)
        Instance = this;
        else
        {
            Debug.Log("Destroying extra UIManager on:" +gameObject.name);
            Destroy(gameObject);
        }
    }

    public void UpdateHeartCounter(int collected, int total)
    {
        Debug.Log("UpdateHeartCounter called: " + collected + "/" + total);
        heartCounterText.text = collected + "/" + total;
    }
}