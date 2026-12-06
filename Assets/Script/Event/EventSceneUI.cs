using UnityEngine;
using UnityEngine.SceneManagement;

public class EventSceneUI : MonoBehaviour
{
    [SerializeField] private RectTransform contentRoot;
    [SerializeField] private UnityEngine.UI.Button passButton;

    private void Start()
    {
        EventData selectedEvent = RunManager.Instance?.SelectedEvent;
        passButton.interactable = selectedEvent != null && selectedEvent.eventPrefab != null;

        if (passButton.interactable)
            Instantiate(selectedEvent.eventPrefab, contentRoot, false);
    }

    public void PassEvent()
    {
        RunManager run = RunManager.Instance;
        if (run == null || !run.CompleteEvent())
            return;

        passButton.interactable = false;
        SceneManager.LoadScene(run.HasEventsRemaining ? EventManager.SelectionScene : EventManager.PreBattleScene);
    }
}
