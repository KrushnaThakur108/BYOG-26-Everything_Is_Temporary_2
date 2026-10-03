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
    }

    private void UpdateButtons()
    {
        lawyerButton.interactable = selectionManager.IsAvailable(CharacterType.Lawyer);

        chiefButton.interactable = selectionManager.IsAvailable(CharacterType.Chief);

        actressButton.interactable = selectionManager.IsAvailable(CharacterType.Actress);
    }

}
