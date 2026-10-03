using UnityEngine;

public class DayStartManager : MonoBehaviour
{
    public static DayStartManager Instance { get; private set; }

    [Header("Starting Time")]
    [SerializeField] private int startingHour = 6;
    [SerializeField] private int startingMinute = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void StartDay()
    {
        Debug.Log("=== DAY START ===");

        Debug.Log("Starting a new day...");

        SetStartingTime();
        PrepareDailyState();
        StartSelectedCharacterStory();
    }

    private void SetStartingTime()
    {
        Debug.Log(
            $"Day starting time: {startingHour:00}:{startingMinute:00}"
        );
    }

    private void PrepareDailyState()
    {
        Debug.Log("Preparing daily state...");

        // Persistent DepositedGold must not be reset here.
    }

    private void StartSelectedCharacterStory()
    {
        Debug.Log("Starting selected character story...");

        // Story managers will be connected later.
    }


    [ContextMenu("TEST - Start Day")]
    private void TestStartDay()
    {
        StartDay();
    }

}
