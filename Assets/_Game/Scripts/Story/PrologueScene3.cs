using UnityEngine;

public class PrologueScene3 : MonoBehaviour
{
    public DialogueManager dialogueManager;

    private void Start()
    {
        DialogueLine[] scene3 =
        {
            // Narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "A woman stood beside the shrine."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Her robes moved gently, though the air itself was still."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "She looked at the empty shrine."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then at the golden bamboo in his hands."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Then at him."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Before you say anything—"
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "I was going to bring it back."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Eventually."
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "You cling tightly to the things that pass."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Then I suppose I should collect enough of them that I never have to let go."
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Is that what you believe?"
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "It's worked so far."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He expected anger."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Instead, she simply watched him."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "So... are you going to curse me?"
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "No."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Then what?"
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "I will give you a boon."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "After I stole from you?"
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Yes."
            },

            // Thief internal monologue
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Nervous,
                position = PortraitPosition.Left,
                type = DialogueType.InternalMonologue,
                text = "This is suspicious."
            }
        };

        dialogueManager.StartDialogue(scene3);
    }
}
