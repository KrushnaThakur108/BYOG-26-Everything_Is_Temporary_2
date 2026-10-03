using UnityEngine;

public class DayStartManager : MonoBehaviour
{
    public static DayStartManager Instance { get; private set; }

    public GameState State => GameManager.Instance.State;

    [Header("Starting Time")]
    [SerializeField] private int startingHour = 6;
    [SerializeField] private int startingMinute = 0;

    [Header("References")]
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private LawyerStoryManager lawyerStoryManager;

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

        Debug.Log("Starting Day " + State.currentDay + " as " + State.currentCharacter);

        SetStartingTime();
        PrepareDailyState();
        StartSelectedCharacterStory();
    }

    private void SetStartingTime()
    {
        if (timeManager == null)
        {
            Debug.LogError("DayStartManager: TimeManager is not assigned!");
            return;
        }

        timeManager.SetTime(startingHour, startingMinute);

        Debug.Log("Day " + State.currentDay + " starting time: " + timeManager.GetFormattedTime());
    }

    private void PrepareDailyState()
    {
        // Carrying Gold belongs only to the current day.
        State.carryingGold = 0;

        Debug.Log( "Daily state prepared. " + "Carrying Gold reset to 0.");

        // IMPORTANT:
        // Deposited Gold is persistent and is NOT reset.
        Debug.Log("Persistent Deposited Gold: " + State.depositedGold);

        Debug.Log("Energy: " + State.energy);
    }

    private void StartSelectedCharacterStory()
    {
        if (State.currentCharacter == CharacterType.None)
        {
            Debug.LogError("DayStartManager: No character has been selected!");

            return;
        }

        switch (State.currentCharacter)
        {
            case CharacterType.Lawyer:


                Debug.Log("Starting LAWYER story.");

                if (lawyerStoryManager == null)
                {
                    Debug.LogError(
                        "DayStartManager: Lawyer Story Manager reference is not assigned!"
                    );

                    return;
                }

                lawyerStoryManager.StartStory();

                break;

            case CharacterType.Chief:

                Debug.Log("Starting CHIEF story.");

                // ChiefStoryManager will be connected later.
                break;

            case CharacterType.Actress:

                Debug.Log("Starting ACTRESS story.");

                // ActressStoryManager will be connected later.
                break;

            default:

                Debug.LogError("Unknown character: " + State.currentCharacter);

                break;
        }
    }

    [ContextMenu("TEST - Start Day")]
    private void TestStartDay()
    {
        StartDay();
    }

}
