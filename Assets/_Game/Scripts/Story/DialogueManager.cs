using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public DialogueUI dialogueUI;
    public PortraitManager portraitManager;

    private DialogueLine[] currentDialogue;
    private int currentIndex;

    public PrologueManager prologueManager;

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

        if (line.type == DialogueType.Narration)
        {
            portraitManager.HideAllPortraits();
            return;
        }

        Debug.Log("Portrait needed for: " +line.speaker + " | Expression: " + line.expression + " | Position: " + line.position);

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

        if (prologueManager != null)
        {
            prologueManager.NextScene();
        }
    }

    //// Testing temporary
    //private void Start()
    //{
    //    DialogueLine[] testDialogue =
    //    {
    //    new DialogueLine
    //    {
    //        speaker = "Narrator",
    //        expression = PortraitExpression.Normal,
    //        position = PortraitPosition.Center,
    //        type = DialogueType.Narration,
    //        text = "By sunset, the thief had reached the road leading to Murai."
    //    },

    //    new DialogueLine
    //    {
    //        speaker = "Thief",
    //        expression = PortraitExpression.Normal,
    //        position = PortraitPosition.Center,
    //        type = DialogueType.InternalMonologue,
    //        text = "Stealing is easy."
    //    },

    //    new DialogueLine
    //    {
    //        speaker = "Thief",
    //        expression = PortraitExpression.Normal,
    //        position = PortraitPosition.Center,
    //        type = DialogueType.InternalMonologue,
    //        text = "Keeping the money is the difficult part."
    //    }
    //};

    //    StartDialogue(testDialogue);
    //}
}
