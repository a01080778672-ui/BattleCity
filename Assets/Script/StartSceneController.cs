using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Linq;

public class StartSceneController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "GameScene";
    [SerializeField] private string mainMenuSceneName = "StartScene";       // 메인 메뉴 씬
    [SerializeField] private string preBattleScene = "PreBattleScene";
    [SerializeField] private string inventoryScene = "CardInventoryScene";
    private static GameObject[] suspendedSceneRoots;
    private static bool inventoryTransitionInProgress;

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

    public void LoadInventoryScene()
    {
        RunManager runManager = RunManager.Instance;

        if (runManager == null)
        {
            Debug.LogError("RunManager가 존재하지 않습니다.");
            return;
        }

        Scene sourceScene = gameObject.scene;
        if (inventoryTransitionInProgress || sourceScene.name == inventoryScene ||
            SceneManager.GetSceneByName(inventoryScene).isLoaded)
            return;

        if (!Application.CanStreamedLevelBeLoaded(inventoryScene))
        {
            Debug.LogError($"Inventory scene '{inventoryScene}' is not in the build settings.", this);
            return;
        }

        runManager.SetLastSceneName(sourceScene.name);
        runManager.StartCoroutine(OpenInventory(sourceScene, inventoryScene));
    }

    public void ExitInventoryScene()
    {
        RunManager runManager = RunManager.Instance;

        if (runManager == null)
        {
            Debug.LogError("RunManager가 존재하지 않습니다.");
            return;
        }

        if (inventoryTransitionInProgress || string.IsNullOrEmpty(runManager.LastSceneName))
            return;

        Scene sourceScene = SceneManager.GetSceneByName(runManager.LastSceneName);
        if (!sourceScene.isLoaded || suspendedSceneRoots == null)
        {
            SceneManager.LoadScene(runManager.LastSceneName);
            return;
        }

        runManager.StartCoroutine(CloseInventory(gameObject.scene, sourceScene));
    }

    private static IEnumerator OpenInventory(Scene sourceScene, string inventorySceneName)
    {
        inventoryTransitionInProgress = true;
        AsyncOperation loading = SceneManager.LoadSceneAsync(inventorySceneName, LoadSceneMode.Additive);
        if (loading != null)
        {
            suspendedSceneRoots = sourceScene.GetRootGameObjects().Where(root => root.activeSelf).ToArray();
            foreach (GameObject root in suspendedSceneRoots)
                root.SetActive(false);

            yield return loading;

            Scene loadedInventory = SceneManager.GetSceneByName(inventorySceneName);
            if (loadedInventory.isLoaded)
                SceneManager.SetActiveScene(loadedInventory);
            else
                RestoreSceneRoots();
        }
        inventoryTransitionInProgress = false;
    }

    private static IEnumerator CloseInventory(Scene loadedInventory, Scene sourceScene)
    {
        inventoryTransitionInProgress = true;
        SceneManager.SetActiveScene(sourceScene);
        AsyncOperation unloading = SceneManager.UnloadSceneAsync(loadedInventory);
        if (unloading != null)
        {
            yield return unloading;
            RestoreSceneRoots();
        }
        else
        {
            SceneManager.SetActiveScene(loadedInventory);
        }
        inventoryTransitionInProgress = false;
    }

    private static void RestoreSceneRoots()
    {
        foreach (GameObject root in suspendedSceneRoots)
        {
            if (root != null)
                root.SetActive(true);
        }
        suspendedSceneRoots = null;
    }
}
