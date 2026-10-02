using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public GameState State => GameManager.Instance.State;


    //private void Start ()
    //{
    //    Debug.Log("Current Game Time: " + GetFormattedTime());

    //    AdvanceTime(30);

    //    Debug.Log("After 30 Minutes: " + GetFormattedTime());

    //    AdvanceTime(60);

    //    Debug.Log("After 1 Hour: " + GetFormattedTime());
    //}


    // Current hour in 24-hour format
    public int CurrentHour
    {
        get
        {
            return State.currentTimeMinutes / 60;
        }
    }

    // Current minute
    public int CurrentMinute
    {
        get
        {
            return State.currentTimeMinutes % 60;
        }
    }

    // Add minutes to the current time
    public void AdvanceTime(int minutes)
    {
        if (minutes <= 0)
            return;

        State.currentTimeMinutes += minutes;

        // Keep time inside a 24-hour clock.
        if (State.currentTimeMinutes >= 1440)
        {
            State.currentTimeMinutes -= 1440;
        }
    }

    // Returns the time as HH:MM
    public string GetFormattedTime()
    {
        return $"{CurrentHour:00}:{CurrentMinute:00}";
    }

}
