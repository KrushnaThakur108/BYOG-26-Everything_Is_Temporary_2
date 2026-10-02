using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public DialogueUI dialogueUI;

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
        dialogueUI.ShowDialogue(currentDialogue[currentIndex]);
    }

    private void EndDialogue()
    {
        dialogueUI.ClearDialogue();

        currentDialogue = null;
        currentIndex = 0;

        Debug.Log("Dialogue finished.");
    }

}
