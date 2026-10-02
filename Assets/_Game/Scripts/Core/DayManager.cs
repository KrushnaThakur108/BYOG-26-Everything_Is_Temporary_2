using UnityEngine;

public class DayManager : MonoBehaviour
{
    public GameState State => GameManager.Instance.State;

    public bool IsGameFinished
    {
        get
        {
            return State.currentDay > 3;
        }
    }

    public void SleepUntilMorning()
    {
        if (IsGameFinished)
            return;

        int currentMinutes = State.currentTimeMinutes;

        // 06:00 = 360 minutes
        int minutesUntilMorning;

        if (currentMinutes < 360)
        {
            minutesUntilMorning = 360 - currentMinutes;
        }
        else
        {
            minutesUntilMorning = (1440 - currentMinutes) + 360;
        }

        float hoursSlept = minutesUntilMorning / 60f;

        int energyRecovered = Mathf.FloorToInt(hoursSlept);

        State.energy = Mathf.Min(
            20,
            State.energy + energyRecovered
        );

        // Move clock to 06:00
        State.currentTimeMinutes = 360;

        // Carrying gold does NOT survive the day
        State.carryingGold = 0;

        // Move to next day
        State.currentDay++;

        State.currentCharacter = CharacterType.None;

        Debug.Log("Slept for " + hoursSlept + " hours. Energy recovered: " + energyRecovered);

        Debug.Log("New Day: " + State.currentDay + " | Time: 06:00" + " | Energy: " + State.energy);

    }

    //private void Start ()
    //{
    //    State.energy = 9;
    //    State.currentTimeMinutes = 690; // 11:30 AM

    //    Debug.Log(
    //        "Before Sleep → Day: " +
    //        State.currentDay +
    //        " | Time: " +
    //        State.currentTimeMinutes +
    //        " | Energy: " +
    //        State.energy
    //    );

    //    SleepUntilMorning();
    //}

}
