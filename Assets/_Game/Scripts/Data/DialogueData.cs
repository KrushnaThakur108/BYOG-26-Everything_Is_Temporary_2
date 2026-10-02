using UnityEngine;


public enum PortraitPosition
{
    Left,
    Center,
    Right
}

[System.Serializable]
public class DialogueLine
{
    public string speaker;
    public string expression;
    public PortraitPosition position;

    [TextArea(2, 5)]
    public string text;

}
