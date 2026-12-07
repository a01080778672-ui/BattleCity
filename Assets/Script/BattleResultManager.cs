using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleResultManager : MonoBehaviour
{
    [SerializeField] private string gameClearSceneName = "GameClearScene";  // 게임 클리어 씬
    [SerializeField] private string gameOverSceneName = "GameOverScene";    // 게임 오버 씬
    [SerializeField] private string PreBattleSceneName = "PreBattleScene";    // 배틀 준비 씬
    [SerializeField] private string EventSelectionScene = "EventSelectionScene";    // 이벤트 선택 씬
    [SerializeField] GameLoopData gameLoopData;


    // 현재 매 프레임마다 플레이어의 체력을 검사하고 있는데 추후에 수정 필요
    public void Update()
    {
        RunManager run = RunManager.Instance;

        if (gameLoopData.player.currHp <= 0)
        {
            run.ChangeLP(-1);

            if (run.CurrentLP <= 0)
                LoadGameOverScene();
            else
            {
                run.WeekPass();
                LoadEventSelectionScene();
            }
        }
        else if(gameLoopData.enemy.currHp <= 0)
        {
            run.PlayerIsWin();
            run.ChangeGold(run.PlayerIncome);
            run.WeekPass();

            if (run.IsGameEnd())
            {
                LoadGameClearScene();
            }
            else
            {
                LoadEventSelectionScene();
            }
        }
    }

    public void LoadGameClearScene()
    {
        RunManager.Instance?.EndRun();
        SceneManager.LoadScene(gameClearSceneName);
    }

    public void LoadGameOverScene()
    {
        RunManager.Instance?.EndRun();
        SceneManager.LoadScene(gameOverSceneName);
    }

    public void LoadPreBattleScene()
    {
        SceneManager.LoadScene(PreBattleSceneName);
    }

    public void LoadEventSelectionScene()
    {
        SceneManager.LoadScene(EventSelectionScene);
    }
}
