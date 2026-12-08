using System.Reflection;
using UnityEngine;

public class OneHitKillPenaltyHandler : MonoBehaviour
{
    private CardUseManager manager;
    private FieldInfo maxBlockField;

    private int originalMax;
    private bool isActive;

    private void Awake()
    {
        maxBlockField = typeof(CardUseManager).GetField(
            "MaxPlayerCapacityBlockCardNumber",
            BindingFlags.Instance | BindingFlags.NonPublic
        );
    }

    public void Apply(CardUseManager target, int currentBlockCount)
    {
        if (maxBlockField == null)
        {
            Debug.LogError("방어 카드 최대 개수 필드를 찾지 못했습니다.");
            return;
        }

        manager = target;

        if (!isActive)
        {
            originalMax = (int)maxBlockField.GetValue(manager);
            isActive = true;
        }

        maxBlockField.SetValue(manager, currentBlockCount);
    }

    private void OnEnable()
    {
        EventBus.Subscribe<EventBus.StartEnemyMainPhaseEvent>(
            OnEnemyMainPhaseStarted
        );
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<EventBus.StartEnemyMainPhaseEvent>(
            OnEnemyMainPhaseStarted
        );
    }

    private void OnEnemyMainPhaseStarted(
        EventBus.StartEnemyMainPhaseEvent e)
    {
        if (!isActive || manager == null || maxBlockField == null)
            return;

        // 원래 방어 카드 최대 세트 수 복구
        maxBlockField.SetValue(manager, originalMax);

        isActive = false;

        Debug.Log("일격필살 패널티 해제!");

        Destroy(this);
    }
}
