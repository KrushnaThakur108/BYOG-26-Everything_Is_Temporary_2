using UnityEngine;

public class PrologueScene1 : MonoBehaviour
{
    public DialogueManager dialogueManager;

    private void Start()
    {
        DialogueLine[] scene1 =
        {
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "By sunset, the thief had reached the road leading to Murai."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "His purse was nearly empty."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Not because someone had stolen from him."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He had simply spent it all."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.InternalMonologue,
                text = "Stealing is easy."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.InternalMonologue,
                text = "Keeping the money is the difficult part."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Ahead, a village rested quietly between the hills."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Murai."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A place where nobody knew his face."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Dialogue,
                text = "Perfect."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He continued down the road."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then something caught his eye."
            }
        };

        dialogueManager.StartDialogue(scene1);
    }
}
