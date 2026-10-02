using UnityEngine;

public enum CharacterType
{
    None,
    Lawyer,
    Chief,
    Actress
}

[System.Serializable]
public class GameState 
{
    // Day
    public int currentDay = 1;

    // Time — stored as minutes from midnight
    public int currentTimeMinutes = 360; // 06:00 AM

    // Resources
    public int energy = 20;
    public int depositedGold = 0;
    public int carryingGold = 0;

    // Current possession
    public CharacterType currentCharacter = CharacterType.None;

    // Characters already used
    public bool lawyerUsed = false;
    public bool chiefUsed = false;
    public bool actressUsed = false;

}
