using UnityEngine;
using System;

public class DialogueManager : MonoBehaviour
{
    public DialogueUI dialogueUI;
    public PortraitManager portraitManager;

    private DialogueLine[] currentDialogue;
    private int currentIndex;

    public PrologueManager prologueManager;

    // Called when the current dialogue sequence finishes
    private Action dialogueCompleteCallback;

    public void StartDialogue(DialogueLine[] dialogue)
    {
        StartDialogue(dialogue, null);
    }

    public void StartDialogue(DialogueLine[] dialogue,Action onComplete)
    {
        if (dialogue == null || dialogue.Length == 0)
            return;

        currentDialogue = dialogue;
        currentIndex = 0;

        dialogueCompleteCallback = onComplete;

        // Make sure the dialogue UI is visible
        if (dialogueUI != null && dialogueUI.dialogueBox != null)
        {
            dialogueUI.dialogueBox.SetActive(true);
        }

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

        if (line.type == DialogueType.Narration)
        {
            portraitManager.HideAllPortraits();
            return;
        }

        Debug.Log("Portrait needed for: " + line.speaker + " | Expression: " + line.expression + " | Position: " + line.position);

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

        // Story-specific callback
        if (dialogueCompleteCallback != null)
        {
            Action callback = dialogueCompleteCallback;

            dialogueCompleteCallback = null;

            callback.Invoke();

            return;
        }

        // Existing Prologue behaviour
        if (prologueManager != null)
        {
            prologueManager.NextScene();
        }

    }

}