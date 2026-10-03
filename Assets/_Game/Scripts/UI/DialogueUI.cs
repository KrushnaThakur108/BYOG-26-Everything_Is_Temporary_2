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

    public void ShowDialogue(DialogueLine line)
    {
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(true);
        }

        dialogueText.text = line.text;

        // Hide both speaker names first
        speakerTextLeft.gameObject.SetActive(false);
        speakerTextRight.gameObject.SetActive(false);

        // Narration has no speaker name
        if (line.type == DialogueType.Narration)
        {
            return;
        }

        // Put speaker name according to character position
        if (line.position == PortraitPosition.Right)
        {
            speakerTextRight.text = line.speaker;
            speakerTextRight.gameObject.SetActive(true);
        }
        else
        {
            speakerTextLeft.text = line.speaker;
            speakerTextLeft.gameObject.SetActive(true);
        }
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
