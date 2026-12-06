/***************************************************************
*file: DayNightCycle.cs
*author: C. Huang
*class: CS 4700 – Game Development
*assignment: Undead Homestead
*date last modified: 12/6/2026
*
*purpose: This program controls the game's day and night cycle,
*updates the clock and day UI, changes nighttime visuals, and
*saves the current time and day between scene transitions.
*
****************************************************************/

using UnityEngine;
using TMPro;

public class DayNightCycle : MonoBehaviour
{
    public enum TimeOfDay
    {
        Day,
        Night
    }

    [Header("Normal Schedule")]
    [SerializeField] private float normalPhaseLengthMinutes = 10f;

    [Header("Debug Settings")]
    [SerializeField] private bool debugMode = true;

    [Tooltip("1x = 10 minutes, 10x = 1 minute, 2x = 5 minutes")]
    [Min(0.01f)]
    [SerializeField] private float timeMultiplier = 1f;

    [Header("Night Visual")]
    [SerializeField] private GameObject nightOverlay;
    [SerializeField] private GameObject spotLight;

    [Header("Clock UI")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text dayText;
    [SerializeField] private GameObject moon;
    [SerializeField] private GameObject sun;

    private TimeOfDay currentTime;
    private float timePassed;
    private int currentDay;

    // Saved clock state that survives scene loads.
    private static bool hasSavedState;
    private static TimeOfDay savedTime;
    private static float savedTimePassed;
    private static int savedDay;

    //property: IsNight
    //purpose: this property returns true when the current time is nighttime
    public bool IsNight => currentTime == TimeOfDay.Night;

    //property: CurrentDay
    //purpose: this property returns the current day number
    public int CurrentDay => currentDay;

    //function: ResetStaticState
    //purpose: this function resets saved clock data when a new Editor Play session begins
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        hasSavedState = false;
        savedTime = TimeOfDay.Day;
        savedTimePassed = 0f;
        savedDay = 1;
    }

    //function: Start
    //purpose: this function restores the saved time and day if they exist; otherwise, it sets the starting time
    private void Start()
    {
        if (hasSavedState)
        {
            currentTime = savedTime;
            timePassed = savedTimePassed;
            currentDay = savedDay;
        }
        else
        {
            currentTime = TimeOfDay.Day;
            timePassed = 0f;
            currentDay = 1;
        }

        UpdateVisuals();
        UpdateTimeText();
        UpdateDayText();
    }

    //function: SaveState
    //purpose: this function stores the current time and day so the next scene can continue from them
    private void SaveState()
    {
        savedTime = currentTime;
        savedTimePassed = timePassed;
        savedDay = currentDay;
        hasSavedState = true;
    }

    //function: OnDestroy
    //purpose: this function saves the clock state when the scene is unloaded
    private void OnDestroy()
    {
        SaveState();
    }

    //function: StartNewDay
    //purpose: this function advances the day and resets the time to 6:00 AM
    public void StartNewDay()
    {
        currentDay++;
        currentTime = TimeOfDay.Day;
        timePassed = 0f;

        UpdateVisuals();
        UpdateTimeText();
        UpdateDayText();

        Debug.Log("Day " + currentDay + " has started.");
    }

    //function: Update
    //purpose: this function advances time and updates the clock and day counter
    private void Update()
    {
        timePassed += Time.deltaTime;

        if (timePassed >= GetCurrentPhaseLengthSeconds())
        {
            SwitchTimeOfDay();
        }

        UpdateTimeText();
        UpdateDayText();
    }

    //function: GetCurrentPhaseLengthSeconds
    //purpose: this function returns the current day or night length in seconds
    private float GetCurrentPhaseLengthSeconds()
    {
        float phaseLengthMinutes = normalPhaseLengthMinutes;

        if (debugMode)
        {
            phaseLengthMinutes /= timeMultiplier;
        }

        return phaseLengthMinutes * 60f;
    }

    //function: SwitchTimeOfDay
    //purpose: this function changes between daytime and nighttime and increases the day counter when necessary
    private void SwitchTimeOfDay()
    {
        timePassed = 0f;

        if (currentTime == TimeOfDay.Day)
        {
            currentTime = TimeOfDay.Night;
            Debug.Log("Night has started.");
        }
        else
        {
            StartNewDay();
        }

        UpdateVisuals();
    }

    //function: UpdateVisuals
    //purpose: this function changes the nighttime overlay, spotlight, moon, and sun based on the current time
    private void UpdateVisuals()
    {
        if (nightOverlay == null)
        {
            return;
        }

        if (currentTime == TimeOfDay.Night)
        {
            nightOverlay.SetActive(true);
            spotLight.SetActive(true);
            sun.SetActive(false);
            moon.SetActive(true);
        }
        else
        {
            nightOverlay.SetActive(false);
            spotLight.SetActive(false);
            sun.SetActive(true);
            moon.SetActive(false);
        }
    }

    //function: UpdateTimeText
    //purpose: this function calculates and displays the current in-game time
    private void UpdateTimeText()
    {
        if (timeText == null)
        {
            return;
        }

        float phaseProgress =
            timePassed / GetCurrentPhaseLengthSeconds();

        int minutesIntoPhase =
            Mathf.FloorToInt(phaseProgress * 720f);

        int totalMinutes;

        if (currentTime == TimeOfDay.Day)
        {
            totalMinutes = 6 * 60 + minutesIntoPhase;
        }
        else
        {
            totalMinutes = 18 * 60 + minutesIntoPhase;

            if (totalMinutes >= 1440)
            {
                totalMinutes -= 1440;
            }
        }

        int hour = totalMinutes / 60;
        int minute = totalMinutes % 60;

        string period = hour >= 12 ? "PM" : "AM";

        int displayHour = hour % 12;

        if (displayHour == 0)
        {
            displayHour = 12;
        }

        timeText.text = string.Format(
            "{0}:{1:00} {2}",
            displayHour,
            minute,
            period
        );
    }

    //function: UpdateDayText
    //purpose: this function displays the current day number in the day UI text
    private void UpdateDayText()
    {
        if (dayText == null)
        {
            return;
        }

        dayText.text = "Day " + currentDay;
    }
}