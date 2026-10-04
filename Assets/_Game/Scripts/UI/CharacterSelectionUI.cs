using UnityEngine;
using UnityEngine.UI;


public class CharacterSelectionUI : MonoBehaviour
{
    [Header("Selection Panel")]
    public GameObject selectionPanel;


    [Header("Buttons")]
    public Button lawyerButton;
    public Button chiefButton;
    public Button actressButton;


    [Header("Selection Manager")]
    public CharacterSelectionManager selectionManager;


    [Header("Story Managers")]
    public LawyerStoryManager lawyerStoryManager;
    public ChiefStoryManager chiefStoryManager;
    public ActressStoryManager actressStoryManager;

    public void ShowSelection()
    {
        selectionPanel.SetActive(true);

        UpdateButtons();
    }


    public void HideSelection()
    {
        selectionPanel.SetActive(false);
    }


    public void SelectLawyer()
    {
        SelectCharacter(CharacterType.Lawyer);
    }


    public void SelectChief()
    {
        SelectCharacter(CharacterType.Chief);
    }


    public void SelectActress()
    {
        SelectCharacter(CharacterType.Actress);
    }


    private void SelectCharacter(CharacterType character)
    {
        if (!selectionManager.SelectCharacter(character))
            return;


        HideSelection();

        Debug.Log("Player selected: " + character);


        // Start the story for the selected character.
        switch (character)
        {
            case CharacterType.Lawyer:

                if (lawyerStoryManager != null)
                {
                    lawyerStoryManager.StartStory();
                }
                else
                {
                    Debug.LogError(
                        "LawyerStoryManager reference is missing!"
                    );
                }

                break;


            case CharacterType.Chief:

                if (chiefStoryManager != null)
                {
                    chiefStoryManager.StartStory();
                }
                else
                {
                    Debug.LogError(
                        "ChiefStoryManager reference is missing!"
                    );
                }

                break;


            case CharacterType.Actress:

                if (actressStoryManager != null)
                {
                    actressStoryManager.StartStory();
                }
                else
                {
                    Debug.LogError(
                        "ActressStoryManager reference is missing!"
                    );
                }

                break;
        }
    }


    private void UpdateButtons()
    {
        lawyerButton.interactable =
            selectionManager.IsAvailable(CharacterType.Lawyer);

        chiefButton.interactable =
            selectionManager.IsAvailable(CharacterType.Chief);

        actressButton.interactable =
            selectionManager.IsAvailable(CharacterType.Actress);
    }
}
