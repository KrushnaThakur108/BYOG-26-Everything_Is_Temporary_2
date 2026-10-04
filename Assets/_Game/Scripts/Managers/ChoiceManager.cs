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
    [SerializeField] private Button choiceButton4;


    [Header("Button Text")]

    [SerializeField] private TMP_Text choiceText1;
    [SerializeField] private TMP_Text choiceText2;
    [SerializeField] private TMP_Text choiceText3;
    [SerializeField] private TMP_Text choiceText4;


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




    // SHOW 1 CHOICE
  
    public void ShowChoice(
        string question,
        string option1,
        Action<int> callback)
    {
        currentCallback = callback;

        questionText.text = question;

        choiceText1.text = option1;


        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(false);
        choiceButton3.gameObject.SetActive(false);
        choiceButton4.gameObject.SetActive(false);


        RemoveAllListeners();


        choiceButton1.onClick.AddListener(() => SelectChoice(0));

        choicePanel.SetActive(true);
    }




    // SHOW 2 CHOICES


    public void ShowChoice(
        string question,
        string option1,
        string option2,
        Action<int> callback)
    {
        currentCallback = callback;

        questionText.text = question;

        choiceText1.text = option1;
        choiceText2.text = option2;


        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(true);
        choiceButton3.gameObject.SetActive(false);
        choiceButton4.gameObject.SetActive(false);


        RemoveAllListeners();


        choiceButton1.onClick.AddListener(
            () => SelectChoice(0)
        );

        choiceButton2.onClick.AddListener(
            () => SelectChoice(1)
        );


        choicePanel.SetActive(true);
    }




    // SHOW 3 CHOICES
  

    public void ShowChoice(
        string question,
        string option1,
        string option2,
        string option3,
        Action<int> callback)
    {
        currentCallback = callback;

        questionText.text = question;

        choiceText1.text = option1;
        choiceText2.text = option2;
        choiceText3.text = option3;


        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(true);
        choiceButton3.gameObject.SetActive(true);
        choiceButton4.gameObject.SetActive(false);


        RemoveAllListeners();


        choiceButton1.onClick.AddListener(
            () => SelectChoice(0)
        );

        choiceButton2.onClick.AddListener(
            () => SelectChoice(1)
        );

        choiceButton3.onClick.AddListener(
            () => SelectChoice(2)
        );


        choicePanel.SetActive(true);
    }



    // SHOW 4 CHOICES
   

    public void ShowChoice(
        string question,
        string option1,
        string option2,
        string option3,
        string option4,
        Action<int> callback)
    {
        currentCallback = callback;

        questionText.text = question;

        choiceText1.text = option1;
        choiceText2.text = option2;
        choiceText3.text = option3;
        choiceText4.text = option4;


        choiceButton1.gameObject.SetActive(true);
        choiceButton2.gameObject.SetActive(true);
        choiceButton3.gameObject.SetActive(true);
        choiceButton4.gameObject.SetActive(true);


        RemoveAllListeners();


        choiceButton1.onClick.AddListener(
            () => SelectChoice(0)
        );

        choiceButton2.onClick.AddListener(
            () => SelectChoice(1)
        );

        choiceButton3.onClick.AddListener(
            () => SelectChoice(2)
        );

        choiceButton4.onClick.AddListener(
            () => SelectChoice(3)
        );


        choicePanel.SetActive(true);
    }



 
    // CHOICE SELECTION


    private void SelectChoice(int choiceIndex)
    {
        HideChoices();


        if (currentCallback != null)
        {
            Action<int> callback = currentCallback;

            currentCallback = null;

            callback.Invoke(choiceIndex);
        }
    }



    // REMOVE BUTTON LISTENERS


    private void RemoveAllListeners()
    {
        choiceButton1.onClick.RemoveAllListeners();
        choiceButton2.onClick.RemoveAllListeners();
        choiceButton3.onClick.RemoveAllListeners();
        choiceButton4.onClick.RemoveAllListeners();
    }



    // HIDE CHOICES
  

    public void HideChoices()
    {
        if (choicePanel != null)
        {
            choicePanel.SetActive(false);
        }
    }
}
