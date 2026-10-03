using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;


public class ChoiceManager : MonoBehaviour
{
    public static ChoiceManager Instance { get; private set; }

    [Header("Choice UI")]
    [SerializeField] private GameObject choicePanel;
    [SerializeField] private TMP_Text questionText;

    [Header("Choice Buttons")]
    [SerializeField] private Button choiceButton1;
    [SerializeField] private Button choiceButton2;
    [SerializeField] private Button choiceButton3;

    [Header("Button Text")]
    [SerializeField] private TMP_Text choiceText1;
    [SerializeField] private TMP_Text choiceText2;
    [SerializeField] private TMP_Text choiceText3;


    [Header("Managers")]
    [SerializeField] private DialogueManager dialogueManager;


    private Action<int> currentCallback;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        HideChoices();
    }

    public void ShowChoice(string question,string option1,string option2,Action<int> callback)
    {
        ShowChoice(question,option1,option2,null,callback);
    }

    public void ShowChoice(string question,string option1,string option2,string option3,Action<int> callback)
    {
        currentCallback = callback;

        questionText.text = question;

        choiceText1.text = option1;
        choiceText2.text = option2;

        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(true);

        if (!string.IsNullOrEmpty(option3))
        {
            choiceText3.text = option3;
            choiceButton3.gameObject.SetActive(true);
        }
        else
        {
            choiceButton3.gameObject.SetActive(false);
        }

        choiceButton1.onClick.RemoveAllListeners();
        choiceButton2.onClick.RemoveAllListeners();
        choiceButton3.onClick.RemoveAllListeners();

        choiceButton1.onClick.AddListener(() => SelectChoice(0));
        choiceButton2.onClick.AddListener(() => SelectChoice(1));
        choiceButton3.onClick.AddListener(() => SelectChoice(2));

        choicePanel.SetActive(true);
    }

    private void SelectChoice(int choiceIndex)
    {
        HideChoices();

        // Re-enable the dialogue box after the player makes a choice.
        if (dialogueManager != null &&
            dialogueManager.dialogueUI != null &&
            dialogueManager.dialogueUI.dialogueBox != null)
        {
            dialogueManager.dialogueUI.dialogueBox.SetActive(true);
        }

        if (currentCallback != null)
        {
            Action<int> callback = currentCallback;

            currentCallback = null;

            callback.Invoke(choiceIndex);
        }
    }

    public void HideChoices()
    {
        if (choicePanel != null)
        {
            choicePanel.SetActive(false);
        }
    }

    [ContextMenu("TEST - Show Choices")]
    private void TestChoice()
    {
        ShowChoice(
            "WHAT SHOULD I DO WITH THE GOLD?",
            "DEPOSIT IT",
            "KEEP IT",
            "IGNORE IT",
            OnTestChoice
        );
    }

    private void OnTestChoice(int choice)
    {
        Debug.Log("TEST CHOICE SELECTED: " + choice);
    }
}
