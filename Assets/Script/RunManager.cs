using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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


    [Header("Player Deck")]
    [SerializeField] private List<CardInstance> playerDeck = new List<CardInstance>();

    [Header("Player Inventory")]
    [SerializeField] private List<CardInstance> playerInventory = new List<CardInstance>();

    [Header("Event Setting")]
    [SerializeField] private int eventRoopCount = 3;

    [Header("Game Option")]
    [SerializeField, Range(0f, 1f)] private float volumeBGM = 1f;
    [SerializeField, Range(0f, 1f)] private float volumeSFX = 1f;

    private int completedEvents;

    public event Action<float> BGMVolumeChanged;
    public event Action<float> SFXVolumeChanged;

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
    public float VolumeBGM => volumeBGM;
    public float VolumeSFX => volumeSFX;

    public IReadOnlyCollection<CardInstance> PlayerDeck => playerDeck;
    public IReadOnlyCollection<CardInstance> PlayerInventory => playerInventory;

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

    // 체력 변경
    public void ChangeHP(int amount)
    {
        currentHP = Mathf.Clamp(currentHP + amount, 0, maxHP);
    }

    // 골드 변경
    public void ChangeGold(int amount)
    {
        playerGold = Mathf.Max(0, playerGold + amount);
    }

    // LP 변경
    public void ChangeLP(int amount)
    {
        currentLP = Mathf.Clamp(currentLP + amount, 0, maxLP);
    }

    // 플레이어 수익 변경
    public void ChangeIncome(int amount)
    {
        playerIncome = Mathf.Max(0, playerIncome + amount);
    }

    // 플레이어 승리 카운트 증가
    public void PlayerIsWin()
    {
        playerWin++;
    }

    // 주차 1 증가
    public void WeekPass()
    {
        week++;
        completedEvents = 0;
    }

    // 게임이 모든 주차를 넘겼는지 확인
    public bool IsGameEnd()
    {
        if (week > maxWeek)
            return true;

        return false;
    }

    // 덱에 카드 추가
    // 추후에 매개변수를 카드 ID로 받도록 수정 필요
    public void AddCardAtDeck(CardInstance card)
    {
        playerDeck.Add(card);
    }

    // 덱에서 카드 제거
    // 추후에 매개변수를 카드 ID로 받도록 수정 필요
    public void RemoveCardAtDeck(CardInstance card)
    {
        playerDeck.Remove(card);
    }

    // 게임 새로 시작 시 런 정보 초기화
    public void BeginRun()
    {
        currentHP = maxHP;
        currentLP = maxLP;
        playerWin = 0;
        week = 0;
        playerGold = 0;
        playerDeck.Clear();         // 시작 덱은 여기에 넣으면 됨
        playerInventory.Clear();    // 시작 인벤토리는 여기에 넣으면 됨
        completedEvents = 0;
        SelectedEvent = null;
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
        return true;
    }

    public void AddCardAtInventory(CardInstance card)
    {
        playerInventory.Add(card);
    }

    public void RemoveCardAtInventory(CardInstance card)
    {
        playerInventory.Remove(card);
    }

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
}
