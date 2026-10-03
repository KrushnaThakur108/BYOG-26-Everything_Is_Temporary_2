using UnityEngine;

public class PrologueScene4 : MonoBehaviour
{
    public DialogueManager dialogueManager;

    private void Start()
    {
        DialogueLine[] scene4 =
        {
            // Narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Kaguya-hime raised her hand."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The golden bamboo began to glow."
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "When morning comes, you may leave your body behind."
            },

            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "You may inhabit one villager."
            },

            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "For one day."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "One day?"
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "From six in the morning until six the next."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "And then?"
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "You return to yourself."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "And I can choose who?"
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

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "Anyone?"
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Anyone."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "And I get their memories?"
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
                text = "Their skills?"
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
                text = "So I get the person..."
            },

            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "...just not the useful parts."
            },

            // Narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Kaguya-hime said nothing."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The thief looked toward the village."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Windows glowed in the distance."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "People were beginning to settle in for the night."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "He had come looking for something valuable."
            },

            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "Now he had something far stranger."
            },

            // Thief
            new DialogueLine
            {
                speaker = "Thief",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Left,
                type = DialogueType.Dialogue,
                text = "What's the catch?"
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Choose carefully."
            },

            // Narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "The light around her began to fade."
            },

            // Kaguya-hime
            new DialogueLine
            {
                speaker = "Kaguya-hime",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Right,
                type = DialogueType.Dialogue,
                text = "Tomorrow."
            },

            // Narration
            new DialogueLine
            {
                speaker = "Narrator",
                expression = PortraitExpression.Normal,
                position = PortraitPosition.Center,
                type = DialogueType.Narration,
                text = "And she was gone."
            }
        };

        dialogueManager.StartDialogue(scene4);
    }
}
