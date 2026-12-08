using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Buttons : MonoBehaviour
{
    [SerializeField] private FSMManager fsmmanager;
    [SerializeField] private bool isTurnButton;

    private CardUseManager cardUseManager;
    private Button turnButton;
    private TMP_Text turnLabel;
    private Button cancelSetButton;

    private void Start()
    {
        if (!isTurnButton) return;

        cardUseManager = FindAnyObjectByType<CardUseManager>();
        turnButton = GetComponent<Button>();
        var font = FindAnyObjectByType<UISetter>()?.CombatFont;
        turnLabel = CreateLabel(transform, "TurnLabel", font);

        var cancel = new GameObject("CancelSetButton", typeof(RectTransform), typeof(Image), typeof(Button));
        var rect = (RectTransform)cancel.transform;
        var turnRect = (RectTransform)transform;
        rect.SetParent(transform.parent, false);
        rect.anchorMin = turnRect.anchorMin;
        rect.anchorMax = turnRect.anchorMax;
        rect.pivot = turnRect.pivot;
        rect.sizeDelta = turnRect.sizeDelta;
        rect.anchoredPosition = turnRect.anchoredPosition + new Vector2(0, turnRect.sizeDelta.y + 12);
        var image = cancel.GetComponent<Image>();
        image.color = new Color32(74, 77, 83, 255);
        cancelSetButton = cancel.GetComponent<Button>();
        cancelSetButton.targetGraphic = image;
        cancelSetButton.onClick.AddListener(CancelSelection);
        CreateLabel(rect, "CancelLabel", font).text = "취소";
        RefreshTurnButton();
    }

    private static TMP_Text CreateLabel(Transform parent, string name, TMP_FontAsset font)
    {
        var label = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        var rect = (RectTransform)label.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        var text = label.GetComponent<TMP_Text>();
        if (font != null) text.font = font;
        text.fontSize = 35;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private void CancelSelection()
    {
        if (cardUseManager.CanEditDefense)
            cardUseManager.CancelDefenseSelection();
        else
            cardUseManager.CancelPendingSets();
        RefreshTurnButton();
    }

    private void LateUpdate()
    {
        if (isTurnButton) RefreshTurnButton();
    }

    private void RefreshTurnButton()
    {
        GameState state = fsmmanager.GetCurrState();
        string label = "상대 턴";
        bool enabled = false;
        bool showCancel = (cardUseManager.CanUndoSets && cardUseManager.PendingSetCount > 0) ||
                          (cardUseManager.CanEditDefense && cardUseManager.SelectedDefenseCards.Count > 0);
        if (cancelSetButton.gameObject.activeSelf != showCancel)
            cancelSetButton.gameObject.SetActive(showCancel);
        switch (state)
        {
            case PlayerMainPhaseState:
                label = "내 턴 종료";
                enabled = true;
                break;
            case EnemyTryBlockPhaseState:
                label = "내 턴 종료";
                break;
            case PlayerSettingBlockPhaseState:
                label = cardUseManager.PendingSetCount > 0 ? "세트 완료" : "세트 없음";
                enabled = true;
                break;
            case PlayerTryBlockPhaseState when cardUseManager.CanEditDefense:
                label = cardUseManager.CheckCurrSelectedBlockCard() > 0 ? "방어 완료" : "방어 없음";
                enabled = true;
                break;
        }

        if (turnLabel.text != label) turnLabel.text = label;
        if (turnButton.interactable != enabled) turnButton.interactable = enabled;
    }

    public void StartInitFSMButtonPutted()
    {
        if (fsmmanager.GetCurrState() == null)
            EventBus.Publish(new EventBus.StartInitPhaseEvent());
        Destroy(gameObject);
    }

    public void GiveEnemyMainPhaseTurnButtonPutted()
    {
        switch (fsmmanager.GetCurrState())
        {
            case PlayerMainPhaseState:
                EventBus.Publish(new EventBus.StartPlayerSettingBlockCardPhaseEvent());
                break;
            case PlayerSettingBlockPhaseState:
                EventBus.Publish(new EventBus.StartEnemyMainPhaseEvent());
                break;
            case PlayerTryBlockPhaseState when cardUseManager != null && cardUseManager.CanEditDefense:
                EventBus.Publish(new EventBus.BlockButtonClicked());
                break;
        }

        if (isTurnButton && turnLabel != null) RefreshTurnButton();
    }

    public void OpenDeckButtonPutted()
    {
        EventBus.Publish(new EventBus.DeckOpenButtonClicked());
    }
}
