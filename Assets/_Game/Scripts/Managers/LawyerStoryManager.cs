using UnityEngine;

public class LawyerStoryManager : MonoBehaviour
{
    public static LawyerStoryManager Instance { get; private set; }

    public GameState State => GameManager.Instance.State;

    [Header("Story State")]
    public LawyerStoryState StoryState = new LawyerStoryState();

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

        // Dialogue will be connected here next.
    }

    [ContextMenu("TEST - Start Lawyer Story")]
    private void TestStartLawyerStory()
    {
        StartStory();
    }
}
