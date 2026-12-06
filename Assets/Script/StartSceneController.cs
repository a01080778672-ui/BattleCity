using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string mainMenuSceneName = "StartScene";       // 메인 메뉴 씬
    [SerializeField] private string preBattleScene = "PreBattleScene";

    public void StartNewRun()
    {
        RunManager.Instance.BeginRun();
        LoadPreBattleScene();
    }

    public void LoadGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void LoadMainMenuScene()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void LoadPreBattleScene()
    {
        SceneManager.LoadScene(preBattleScene);
    }
}
