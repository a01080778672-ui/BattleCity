using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct PlayerCard
{
    public int id;
    public int amount;

    public PlayerCard(int id, int amount)
    {
        this.id = id;
        this.amount = amount;
    }
}

public struct EnemyCard
{
    public int id;
    public int amount;

    public EnemyCard(int id, int amount)
    {
        this.id = id;
        this.amount = amount;
    }
}

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    [Header("Player Status")]
    [SerializeField] private int maxHP = 10;
    [SerializeField] private int currentHP = 10;

    [SerializeField] private int maxLP = 3;
    [SerializeField] private int currentLP = 3;

    [SerializeField] private int playerWin = 0;

    [SerializeField] private int week = 0;
    [SerializeField] private int maxWeek = 4;

    [SerializeField] private int playerGold = 0;
    [SerializeField] private int playerIncome = 5;

    [SerializeField] private bool isPlayerSawTutorial = false;

    private string lastSceneName;

    private List<PlayerCard> playerStartDeck = new List<PlayerCard>();
    private List<PlayerCard> playerDeck = new List<PlayerCard>();
    private List<EnemyCard> enemyDeck = new List<EnemyCard>();

    private List<EnemyCard> enemyDeck_1 = new List<EnemyCard>();
    private List<EnemyCard> enemyDeck_2 = new List<EnemyCard>();
    // private List<PlayerCard> playerInventory = new List<PlayerCard>();

    [Header("Enemy List")]
    [SerializeField] private EnemyData[] enemyDatas;

    [Header("Event Setting")]
    [SerializeField] private int eventRoopCount = 3;

    [Header("Game Option")]
    [SerializeField, Range(0f, 1f)] private float volumeBGM = 1f;
    [SerializeField, Range(0f, 1f)] private float volumeSFX = 1f;

    private int completedEvents;

    public event Action<float> BGMVolumeChanged;
    public event Action<float> SFXVolumeChanged;
    public event Action PlayerStatusChanged;

    public EventData SelectedEvent { get; private set; }
    public bool HasEventsRemaining => completedEvents < eventRoopCount;
    public bool HasCompletedAllWeeks => week >= maxWeek;

    public int MaxHP => maxHP;
    public int CurrentHP => currentHP;
    public int MaxLP => maxLP;
    public int CurrentLP => currentLP;
    public int PlayerWin => playerWin;
    public int Week => week + 1;
    public int MaxWeek => maxWeek;
    public int PlayerGold => playerGold;
    public int PlayerIncome => playerIncome;
    public bool IsPlayerSawTutorial => isPlayerSawTutorial;
    public string LastSceneName => lastSceneName;
    public EnemyData[] EnemyDatas => enemyDatas;
    public int CompletedEvents => completedEvents;
    public float VolumeBGM => volumeBGM;
    public float VolumeSFX => volumeSFX;

    public IReadOnlyCollection<PlayerCard> PlayerDeck => playerDeck;
    public IReadOnlyCollection<EnemyCard> EnemyDeck => enemyDeck;
    // public IReadOnlyCollection<PlayerCard> PlayerInventory => playerInventory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SetPlayerStartDeck();
        SetEnemyDeck();

        if (GetCurrentEnemy().enemyID == 1)
            enemyDeck = enemyDeck_1;
        else
            enemyDeck = enemyDeck_2;
    }


    // 플레이어 시작 덱 생성 함수
    private void SetPlayerStartDeck()
    {
        playerStartDeck.Add(new PlayerCard(id: 1, amount: 4));
        playerStartDeck.Add(new PlayerCard(id: 20, amount: 1));
        playerStartDeck.Add(new PlayerCard(id: 10, amount: 1));
        playerStartDeck.Add(new PlayerCard(id: 5, amount: 4));

        //playerStartDeck.Add(new PlayerCard(id: 1, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 3, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 4, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 5, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 6, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 7, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 8, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 9, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 10, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 11, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 12, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 13, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 14, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 15, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 16, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 17, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 18, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 19, amount: 1));
        //playerStartDeck.Add(new PlayerCard(id: 20, amount: 1));

    }

    private void SetEnemyDeck()
    {
        enemyDeck_1.Add(new EnemyCard(id: 1, amount: 4));
        enemyDeck_1.Add(new EnemyCard(id: 13, amount: 2));
        enemyDeck_1.Add(new EnemyCard(id: 14, amount: 1));
        enemyDeck_1.Add(new EnemyCard(id: 15, amount: 3));
        enemyDeck_1.Add(new EnemyCard(id: 19, amount: 2));

        enemyDeck_2.Add(new EnemyCard(id: 1, amount: 3));
        enemyDeck_2.Add(new EnemyCard(id: 4, amount: 3));
        enemyDeck_2.Add(new EnemyCard(id: 10, amount: 2));
        enemyDeck_2.Add(new EnemyCard(id: 20, amount: 2));
        enemyDeck_2.Add(new EnemyCard(id: 12, amount: 2));
    }

    // 체력 변경
    public void ChangeHP(int amount)
    {
        currentHP = Mathf.Clamp(currentHP + amount, 0, maxHP);
    }

    // 골드 변경
    public void ChangeGold(int amount)
    {
        int newGold = Mathf.Max(0, playerGold + amount);
        if (newGold == playerGold)
            return;

        playerGold = newGold;
        PlayerStatusChanged?.Invoke();
    }

    // LP 변경
    public void ChangeLP(int amount)
    {
        int newLP = Mathf.Clamp(currentLP + amount, 0, maxLP);
        if (newLP == currentLP)
            return;

        currentLP = newLP;
        PlayerStatusChanged?.Invoke();
    }

    // 플레이어 수익 변경
    public void ChangeIncome(int amount)
    {
        int newIncome = Mathf.Max(0, playerIncome + amount);
        if (newIncome == playerIncome)
            return;

        playerIncome = newIncome;
        PlayerStatusChanged?.Invoke();
    }

    // 플레이어 승리 카운트 증가
    public void PlayerIsWin()
    {
        playerWin++;
        PlayerStatusChanged?.Invoke();
    }

    // 주차 1 증가
    public void WeekPass()
    {
        week++;
        completedEvents = 0;
        PlayerStatusChanged?.Invoke();
    }

    // 게임이 모든 주차를 넘겼는지 확인
    public bool IsGameEnd()
    {
        if (week > maxWeek)
            return true;

        return false;
    }

    // 덱에 카드 추가
    public void AddCardAtPlayerDeck(int cardId, int cardAmount)
    {
        int index = playerDeck.FindIndex(card => card.id == cardId);

        if (index == -1) // 만약 cardID 카드가 덱에 존재하지 않는다면
        {
            playerDeck.Add(new PlayerCard(id: cardId, amount: cardAmount));
            return;
        }
        
        PlayerCard existingCard = playerDeck[index];
        existingCard.amount++;
        playerDeck[index] = existingCard;
    }

    // 덱에서 카드 한 장 제거
    public void RemoveCardAtPlayerDeck(int cardId)
    {
        int index = playerDeck.FindIndex(card => card.id == cardId);

        if (index == -1) //id에 해당하는 카드가 덱에 없다면
            return;

        PlayerCard existingCard = playerDeck[index];

        if (existingCard.amount == 1) // 만약 1장이라면 삭제
        {
            playerDeck.RemoveAt(index);
            return;
        }

        existingCard.amount--;
        playerDeck[index] = existingCard;
    }

    // 게임 새로 시작 시 런 정보 초기화
    public void BeginRun()
    {
        currentHP = maxHP;
        currentLP = maxLP;
        playerWin = 0;
        week = 0;
        playerGold = 0;
        playerDeck = new List<PlayerCard>(playerStartDeck);
        // playerInventory.Clear();    // 시작 인벤토리는 여기에 넣으면 됨
        completedEvents = 0;
        SelectedEvent = null;
        PlayerStatusChanged?.Invoke();
    }

    // 이벤트 실행
    public bool TrySelectEvent(EventData eventData)
    {
        if (eventData == null || eventData.eventPrefab == null || SelectedEvent != null || !HasEventsRemaining)
            return false;

        SelectedEvent = eventData;
        return true;
    }

    // 이벤트 완료
    public bool CompleteEvent()
    {
        if (SelectedEvent == null)
            return false;

        SelectedEvent = null;
        completedEvents++;
        PlayerStatusChanged?.Invoke();
        return true;
    }

    public EnemyData GetCurrentEnemy()
    {
        return enemyDatas[week];
    }

    //public void AddCardAtInventory(CardInstance card)
    //{
    //    playerInventory.Add(card);
    //}

    //public void RemoveCardAtInventory(CardInstance card)
    //{
    //    playerInventory.Remove(card);
    //}

    public void SetBGMVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (volumeBGM == volume)
            return;

        volumeBGM = volume;
        BGMVolumeChanged?.Invoke(volume);
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        if (volumeSFX == volume)
            return;

        volumeSFX = volume;
        SFXVolumeChanged?.Invoke(volume);
    }

    public void PlayerSawTutorial()
    {
        isPlayerSawTutorial = true;
    }

    public void SetLastSceneName(string name)
    {
        lastSceneName = name;
    }

    public void EndRun()
    {
        if (Instance != this) return;

        Instance = null;
        Destroy(gameObject);
    }
}
