using UnityEngine;

public class NPCInteract : MonoBehaviour
{
    public GameObject dialogueUI;   // Assign your DialoguePanel here
    public TMPro.TextMeshProUGUI dialogueText; // Or Text if you're not using TMP
    [TextArea] public string textToShow = "Hello there!";

    private bool playerInside = false;
    private bool dialogueOpen = false;

    void Update()
    {
        if (playerInside && Input.GetKeyDown(KeyCode.E))
        {
            ToggleDialogue();
        }
    }

    private void ToggleDialogue()
    {
        dialogueOpen = !dialogueOpen;

        dialogueUI.SetActive(dialogueOpen);

        if (dialogueOpen)
        {
            dialogueText.text = textToShow;
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            playerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            dialogueUI.SetActive(false);
            dialogueOpen = false;
            Time.timeScale = 1f;
        }
    }
}
