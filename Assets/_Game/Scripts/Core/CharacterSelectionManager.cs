using UnityEngine;

public class CharacterSelectionManager : MonoBehaviour
{
    public GameState State => GameManager.Instance.State;

    public bool IsAvailable(CharacterType character)
    {
        switch (character)
        {
            case CharacterType.Lawyer:
                return !State.lawyerUsed;

            case CharacterType.Chief:
                return !State.chiefUsed;

            case CharacterType.Actress:
                return !State.actressUsed;

            default:
                return false;
        }
    }

    public bool SelectCharacter(CharacterType character)
    {
        if (!IsAvailable(character))
        {
            Debug.Log("Character already used: " + character);
            return false;
        }


        State.currentCharacter = character;

        switch (character)
        {
            case CharacterType.Lawyer:
                State.lawyerUsed = true;
                break;

            case CharacterType.Chief:
                State.chiefUsed = true;
                break;

            case CharacterType.Actress:
                State.actressUsed = true;
                break;
        }

        Debug.Log("Selected Character: " + State.currentCharacter);

        return true;

    }

    //private void Start()
    //{
    //    Debug.Log("=== CHARACTER SELECTION TEST ===");

    //    Debug.Log("Lawyer available: " + IsAvailable(CharacterType.Lawyer));
    //    Debug.Log("Chief available: " + IsAvailable(CharacterType.Chief));
    //    Debug.Log("Actress available: " + IsAvailable(CharacterType.Actress));

    //    SelectCharacter(CharacterType.Lawyer);

    //    Debug.Log("Current Character: " + State.currentCharacter);

    //    Debug.Log("Lawyer available after selection: "
    //        + IsAvailable(CharacterType.Lawyer));

    //    Debug.Log("Chief available after selection: "
    //        + IsAvailable(CharacterType.Chief));

    //    Debug.Log("Actress available after selection: "
    //        + IsAvailable(CharacterType.Actress));
    //}

}
