using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public DialogueUI dialogueUI;
    public PortraitManager portraitManager;

    private DialogueLine[] currentDialogue;
    private int currentIndex;

    public void StartDialogue(DialogueLine[] dialogue)
    {
        if (dialogue == null || dialogue.Length == 0)
            return;

        currentDialogue = dialogue;
        currentIndex = 0;

        ShowCurrentLine();
    }

    public void NextLine()
    {
        if (currentDialogue == null)
            return;

        currentIndex++;

        if (currentIndex >= currentDialogue.Length)
        {
            EndDialogue();
            return;
        }

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        DialogueLine line = currentDialogue[currentIndex];

        dialogueUI.ShowDialogue(line);

        // Narrator has no portrait.
        if (line.speaker == "Narrator")
        {
            return;
        }

        Debug.Log(
            "Portrait needed for: " +
            line.speaker +
            " | Expression: " +
            line.expression +
            " | Position: " +
            line.position
        );
    }

    private void EndDialogue()
    {
        dialogueUI.ClearDialogue();

        if (portraitManager != null)
        {
            portraitManager.HideAllPortraits();
        }

        currentDialogue = null;
        currentIndex = 0;

        Debug.Log("Dialogue finished.");
    }

}
