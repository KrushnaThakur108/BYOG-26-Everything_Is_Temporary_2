using UnityEngine;

public class PrologueScene2 : MonoBehaviour
{
    public DialogueManager dialogueManager;


    private void Start()
    {
        DialogueLine[] scene2 =
        {
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A small wooden shrine stood beside the road, almost hidden among the bamboo."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Inside the shrine, a piece of golden bamboo rested upon a velvet cushion."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Its top had been cut open, revealing a tiny golden princess within."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief stopped."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He looked around."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Nobody."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Dialogue,
                text = "Well... that's valuable."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He carefully lifted the golden bamboo from the cushion."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Dialogue,
                text = "Thank you."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He turned to leave."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The wind stopped."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The bamboo around the shrine fell completely still."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief slowly turned back."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A pale light had appeared behind him."
            }
        };

        dialogueManager.StartDialogue(scene2);
    }

}
