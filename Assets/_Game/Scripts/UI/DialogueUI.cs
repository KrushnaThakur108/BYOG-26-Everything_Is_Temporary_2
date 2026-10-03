using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text speakerText;
    public TMP_Text dialogueText;

    [Header("Dialogue Box")]
    public GameObject dialogueBox;

    public void ShowDialogue(DialogueLine line)
    {
        if (dialogueBox != null)
        {
            dialogueBox.SetActive(true);
        }

        speakerText.text = line.speaker;
        dialogueText.text = line.text;
    }

    public void ClearDialogue()
    {
        speakerText.text = "";
        dialogueText.text = "";

        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }
    }
}
