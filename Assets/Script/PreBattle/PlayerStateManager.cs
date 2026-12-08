using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStateManager : MonoBehaviour
{
    [Header("Player Status UI")]
    [SerializeField] private TextMeshProUGUI winCountText;
    [SerializeField] private TextMeshProUGUI weekText;
    [SerializeField] private TextMeshProUGUI playerLPText;
    [SerializeField] private TextMeshProUGUI playerGoldText;
    [SerializeField] private TextMeshProUGUI playerIncomeText;

    [Header("Event State Icon")]
    [SerializeField] private Image day1;
    [SerializeField] private Image day2;
    [SerializeField] private Image day3;
    [SerializeField] private Image day4;

    private RunManager subscribedRun;
    
    private void OnEnable()
    {
        subscribedRun = RunManager.Instance;
        if (subscribedRun == null)
            return;

        subscribedRun.PlayerStatusChanged += UpdatePlayerStateUI;
        UpdatePlayerStateUI();
    }

    private void OnDisable()
    {
        if (subscribedRun != null)
            subscribedRun.PlayerStatusChanged -= UpdatePlayerStateUI;

        subscribedRun = null;
    }

    public void UpdatePlayerStateUI()
    {
        RunManager run = RunManager.Instance;

        if (run == null)
            return;

        // 플레이어 상태 텍스트 업데이트
        winCountText.text = $"X {run.PlayerWin}";
        weekText.text = $"Week {run.Week} / {run.MaxWeek}";
        playerLPText.text = $"LP: {run.CurrentLP} / {run.MaxLP}";
        playerGoldText.text = $"{run.PlayerGold}";
        playerIncomeText.text = $"+ {run.PlayerIncome}";

        // 이벤트 루프 상태 아이콘 업데이트
        switch (run.CompletedEvents)
        {
            case 0:
                day1.color = Color.yellow;
                day2.color = Color.white;
                day3.color = Color.white;
                day4.color = Color.white;
                break;

            case 1:
                day1.color = Color.gray;
                day2.color = Color.yellow;
                day3.color = Color.white;
                day4.color = Color.white;
                break;

            case 2:
                day1.color = Color.gray;
                day2.color = Color.gray;
                day3.color = Color.yellow;
                day4.color = Color.white;
                break;

            case 3:
                day1.color = Color.gray;
                day2.color = Color.gray;
                day3.color = Color.gray;
                day4.color = Color.yellow;
                break;

            default:
                day1.color = Color.white;
                day2.color = Color.white;
                day3.color = Color.white;
                day4.color = Color.white;
                break;
        }

        if (run.Week == 1)
        {
            day1.color = Color.gray;
            day2.color = Color.gray;
            day3.color = Color.gray;
            day4.color = Color.yellow;
        }
    }
}