using UnityEngine;

public class PrologueScene5 : MonoBehaviour
{
    public DialogueManager dialogueManager;

    private void Start()
    {
        DialogueLine[] scene5 =
        {
            // Narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The wind returned."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The bamboo whispered once more."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief stood alone beside the shrine."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He looked at the golden bamboo."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then toward Murai."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He didn't understand what Kaguya-hime wanted."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "But he understood one thing."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "She had given him an opportunity."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "And opportunities were meant to be used."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "One person."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "One day."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Who should I become?"
            },

            // Narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A few possibilities crossed his mind."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Maybe a lawyer."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Or the Village Chief."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Perhaps an actress."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "There's bound to be people like that in every village."
            },

            // Final narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Tomorrow morning, the thief would wake in someone else's life."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He just had to choose who it would be."
            }
        };

        dialogueManager.StartDialogue(scene5);
    }

}
