using UnityEngine;

public class LawyerStoryManager : MonoBehaviour
{
    public static LawyerStoryManager Instance { get; private set; }

    public GameState State => GameManager.Instance.State;

    [Header("Story State")]
    public LawyerStoryState StoryState = new LawyerStoryState();

    [Header("References")]
    [SerializeField] private DialogueManager dialogueManager;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartStory()
    {
        Debug.Log("=== LAWYER STORY START ===");

        ResetStoryState();

        StartScene1();
    }

    private void ResetStoryState()
    {
        StoryState.Reset();

        Debug.Log("Lawyer story state reset.");
    }

    private void StartScene1()
    {
        Debug.Log("LAWYER — Scene 1: A Different Life");

        DialogueLine[] scene1Dialogue =
        {
        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "At exactly six in the morning, the thief opened his eyes."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "The ceiling was unfamiliar."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "So was the room."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "He sat up slowly."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "A neat desk stood beside the bed. Papers were arranged in careful stacks. A coat hung beside the door."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "He looked down at his hands."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "They weren't his usual hands."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "The thief stared at them for a moment."
        },

        new DialogueLine
        {
            speaker = "Thief",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.InternalMonologue,
            text = "Right."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "A pause."
        },

        new DialogueLine
        {
            speaker = "Thief",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.InternalMonologue,
            text = "This is going to take some getting used to."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "On the desk was a nameplate."
        },

        new DialogueLine
        {
            speaker = "Narrator",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Center,
            type = DialogueType.Narration,
            text = "LAWYER"
        },

        new DialogueLine
        {
            speaker = "Thief",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Left,
            type = DialogueType.Dialogue,
            text = "So this is what a lawyer's room looks like."
        },

        new DialogueLine
        {
            speaker = "Thief",
            expression = PortraitExpression.Normal,
            position = PortraitPosition.Left,
            type = DialogueType.Dialogue,
            text = "Disappointingly normal."
        }
    };

        dialogueManager.StartDialogue(scene1Dialogue,OnScene1DialogueFinished);
    }

    private void OnScene1DialogueFinished()
    {
        Debug.Log("LAWYER Scene 1 opening dialogue finished.");

        // Search belongings will be implemented next.
    }

    [ContextMenu("TEST - Start Lawyer Story")]
    private void TestStartLawyerStory()
    {
        StartStory();
    }
}
