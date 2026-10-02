using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class DialogueUI : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text speakerText;
    public TMP_Text dialogueText;

    public void ShowDialogue(DialogueLine line)
    {
        speakerText.text = line.speaker;
        dialogueText.text = line.text;
    }

    public void ClearDialogue()
    {
        speakerText.text = "";
        dialogueText.text = "";
    }
}
