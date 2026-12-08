using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PreBattleUIManager : MonoBehaviour
{
    [Header("Enemy Information")]
    [SerializeField] private TextMeshProUGUI enemyNameText;
    [SerializeField] private Button enemyAvatar;

    [Header("Game Scene")]
    [SerializeField] private string gameSceneName = "GameScene";

    private void Start()
    {
        RunManager run = RunManager.Instance;

        if (run == null)
            return;

        enemyNameText.text = run.GetCurrentEnemy().enemyName;
        enemyAvatar.image.sprite = run.GetCurrentEnemy().avatarImage;
    }

    public void BattleStart()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
