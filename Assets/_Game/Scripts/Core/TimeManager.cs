using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public GameState State => GameManager.Instance.State;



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

    // Set the current time directly
    public void SetTime(int hour, int minute)
    {
        hour = Mathf.Clamp(hour, 0, 23);
        minute = Mathf.Clamp(minute, 0, 59);

        State.currentTimeMinutes = (hour * 60) + minute;
    }

    // Returns the time as HH:MM
    public string GetFormattedTime()
    {
        return $"{CurrentHour:00}:{CurrentMinute:00}";
    }

}
