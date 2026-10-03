using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text speakerTextLeft;
    public TMP_Text speakerTextRight;
    public TMP_Text dialogueText;

    [Header("Dialogue Box")]
    public GameObject dialogueBox;

    [Header("Speaker Colors")]
    public Color leftSpeakerColor = Color.cyan;
    public Color rightSpeakerColor = Color.yellow;
    public Color narratorColor = Color.white;

    public void ShowDialogue(DialogueLine line)
    {
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(true);
        }

        // Hide both speaker names first
        speakerTextLeft.gameObject.SetActive(false);
        speakerTextRight.gameObject.SetActive(false);

        // Narration
        if (line.type == DialogueType.Narration)
        {
            dialogueText.color = narratorColor;
            dialogueText.text = line.text;
            return;
        }

        // Left speaker
        if (line.position == PortraitPosition.Left)
        {
            speakerTextLeft.text = line.speaker;
            speakerTextLeft.color = leftSpeakerColor;
            speakerTextLeft.gameObject.SetActive(true);

            dialogueText.color = leftSpeakerColor;
        }
        // Right speaker
        else if (line.position == PortraitPosition.Right)
        {
            speakerTextRight.text = line.speaker;
            speakerTextRight.color = rightSpeakerColor;
            speakerTextRight.gameObject.SetActive(true);

            dialogueText.color = rightSpeakerColor;
        }
        // Center speaker
        else
        {
            speakerTextLeft.text = line.speaker;
            speakerTextLeft.color = narratorColor;
            speakerTextLeft.gameObject.SetActive(true);

            dialogueText.color = narratorColor;
        }

        dialogueText.text = line.text;
    }

    public void ClearDialogue()
    {
        speakerTextLeft.text = "";
        speakerTextRight.text = "";
        dialogueText.text = "";

        speakerTextLeft.gameObject.SetActive(false);
        speakerTextRight.gameObject.SetActive(false);

        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }
    }
}
