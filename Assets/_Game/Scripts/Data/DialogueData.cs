using UnityEngine;


public enum PortraitPosition
{
    Left,
    Center,
    Right
}

public enum DialogueType
{
    Dialogue,
    InternalMonologue,
    Narration
}

public enum PortraitExpression
{
    Nervous,
    Normal,
    Anger
}

[System.Serializable]
public class DialogueLine
{
    public string speaker;

    public PortraitExpression expression;

    public PortraitPosition position;

    public DialogueType type;

    [TextArea(2, 5)]
    public string text;

}
