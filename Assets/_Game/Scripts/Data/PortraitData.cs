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
public class PortraitData : MonoBehaviour
{
    public CharacterID character;
    public PortraitExpression expression;
    public Sprite sprite;
}
