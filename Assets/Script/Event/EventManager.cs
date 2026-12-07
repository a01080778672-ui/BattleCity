using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EventManager : MonoBehaviour
{
    internal const string SelectionScene = "EventSelectionScene";
    internal const string PreBattleScene = "PreBattleScene";
    private const string EventScene = "EventScene";
    private const string MarketScene = "MarketScene";

    [Header("Event Data")]
    [SerializeField] private EventData[] eventDatabase;

    [Header("Event UI")]
    [SerializeField] private Image[] eventImages;

    private EventData[] selectedEvents;

    private void Start()
    {
        RunManager run = RunManager.Instance;
        if (run != null)
        {
            // BattleResultManager sends both non-terminal outcomes back through this scene.
            if (run.HasCompletedAllWeeks)
            {
                run.EndRun();

                SceneManager.LoadScene("GameClearScene");
                return;
            }

            if (!run.HasEventsRemaining)
            {
                SceneManager.LoadScene(PreBattleScene);
                return;
            }
        }

        GenerateRandomEvents();
    }

    public void GenerateRandomEvents()
    {
        List<EventData> availableEvents = new List<EventData>();
        foreach (EventData eventData in eventDatabase)
        {
            if (eventData != null && eventData.eventPrefab != null)
                availableEvents.Add(eventData);
        }

        selectedEvents = new EventData[eventImages.Length];
        for (int i = 0; i < eventImages.Length; i++)
        {
            Image eventImage = eventImages[i];
            bool hasChoice = availableEvents.Count > 0;
            eventImage.gameObject.SetActive(hasChoice);
            if (!hasChoice)
                continue;

            int randomIndex = Random.Range(0, availableEvents.Count);
            EventData selectedEvent = availableEvents[randomIndex];
            availableEvents.RemoveAt(randomIndex);
            selectedEvents[i] = selectedEvent;
            eventImage.sprite = selectedEvent.eventImage;
        }

        if (eventImages.Length > 0 && selectedEvents[0] == null)
            Debug.LogError("No selectable events have a UI prefab assigned.", this);
    }

    public EventData GetSelectedEvent(int index)
    {
        if (selectedEvents == null || index < 0 || index >= selectedEvents.Length)
            return null;

        return selectedEvents[index];
    }

    public void SelectEvent(int index)
    {
        RunManager run = RunManager.Instance;
        EventData selectedEvent = GetSelectedEvent(index);
        if (run == null || !run.TrySelectEvent(selectedEvent))
            return;

        SceneManager.LoadScene(selectedEvent.isMarket ? MarketScene : EventScene);
    }

    public string GetEventDescription(int index)
    {
        return GetSelectedEvent(index)?.description ?? "";
    }
}
