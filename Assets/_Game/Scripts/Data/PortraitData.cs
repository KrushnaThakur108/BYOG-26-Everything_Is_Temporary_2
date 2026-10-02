using UnityEngine;


public enum CharacterID
{
    None,
    Thief,
    KaguyaHime,
    Lawyer,
    Chief,
    Actress,
    Athlete
}

[System.Serializable]
public class NewMonoBehaviourScript : MonoBehaviour
{
    public CharacterID character;
    public string expression;
    public Sprite sprite;
}
