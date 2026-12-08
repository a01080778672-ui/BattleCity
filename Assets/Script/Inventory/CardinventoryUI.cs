using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardInventoryUI : MonoBehaviour
{
    [Header("Database")]
    [SerializeField] private CardDB cardDB;

    [Header("Card Settings")]
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Transform content;

    [SerializeField] private Vector2 baseCardSize = new Vector2(100f, 150f);

    [Header("Scroll Settings")]
    [SerializeField] private ScrollRect scrollRect;

    [Header("Card Count")]
    [SerializeField] private TMP_Text cardCountText;

    // CardDB에서 가져온 카드 목록 캐싱 (ID -> CardDataSO)
    private Dictionary<int, CardDataSO> dbCardMap = new Dictionary<int, CardDataSO>();

    // CardInstance 생성 및 GetAttack/GetPower 호출 시 NullReference 방지를 위한 인벤토리 전용 임시 객체
    private ModifierSystem dummyModifierSystem;
    private EntityInstance dummyOwner;

    // 원래 카드 순서
    private List<CardInstance> originalCards = new List<CardInstance>();

    // 현재 표시할 카드 순서
    private List<CardInstance> currentCards = new List<CardInstance>();

    // 생성된 카드 UI 목록
    private List<GameObject> spawnedCards = new List<GameObject>();

    // 인벤토리 데이터가 새로 로드되었을 때 정렬 UI에 알리는 이벤트
    public event Action OnInventoryReloaded;

    private void Awake()
    {
        SetupScrollView();
        InitDummyObjects();
    }

    private void OnEnable()
    {
        LoadDeckFromRunManager();
    }

    private void Start()
    {
        LoadDeckFromRunManager();
    }

    // ModifierSystem(MonoBehaviour)과 EntityInstance(일반 클래스)를 안전하게 초기화
    private void InitDummyObjects()
    {
        if (dummyModifierSystem == null)
        {
            dummyModifierSystem = GetComponent<ModifierSystem>();
            if (dummyModifierSystem == null)
                dummyModifierSystem = gameObject.AddComponent<ModifierSystem>();
        }

        if (dummyOwner == null)
        {
            dummyOwner = (EntityInstance)FormatterServices.GetUninitializedObject(typeof(EntityInstance));

            FieldInfo[] fields = typeof(EntityInstance).GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            foreach (FieldInfo field in fields)
            {
                if (field.FieldType == typeof(List<Modifier>) && field.GetValue(dummyOwner) == null)
                {
                    field.SetValue(dummyOwner, new List<Modifier>());
                }
            }
        }
    }

    // 연결된 CardDB 에셋의 Cards 필드에서 데이터를 읽어와 매핑
    private void CacheCardDB()
    {
        dbCardMap.Clear();

        if (cardDB == null)
        {
            Debug.LogWarning("[CardInventoryUI] 인스펙터의 Card DB 칸에 CardDB 에셋을 드래그해서 연결해주세요!");
            return;
        }

        FieldInfo cardsField = typeof(CardDB).GetField("Cards", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                            ?? typeof(CardDB).GetField("cards", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        if (cardsField != null && cardsField.GetValue(cardDB) is IList cardsList)
        {
            for (int i = 0; i < cardsList.Count; i++)
            {
                if (cardsList[i] is CardDataSO so && so != null)
                {
                    int key = so.cardId > 0 ? so.cardId : i;
                    if (!dbCardMap.ContainsKey(key))
                    {
                        dbCardMap.Add(key, so);
                    }
                }
            }
        }
    }

    // RunManager.Instance.PlayerDeck 데이터를 가져와 CardInstance 리스트로 변환
    public void LoadDeckFromRunManager()
    {
        if (RunManager.Instance == null)
        {
            Debug.LogWarning("RunManager 인스턴스가 존재하지 않습니다.");
            SetCards(null);
            return;
        }

        if (dbCardMap.Count == 0)
        {
            CacheCardDB();
        }

        List<CardInstance> convertedCards = new List<CardInstance>();

        foreach (PlayerCard playerCard in RunManager.Instance.PlayerDeck)
        {
            for (int i = 0; i < playerCard.amount; i++)
            {
                CardInstance instance = CreateCardInstanceById(playerCard.id);

                if (instance != null)
                {
                    convertedCards.Add(instance);
                }
            }
        }

        SetCards(convertedCards);
        OnInventoryReloaded?.Invoke();
    }

    // CardDB에서 조회한 CardDataSO로 CardInstance 생성
    private CardInstance CreateCardInstanceById(int cardId)
    {
        CardDataSO dataSO = GetCardDataSO(cardId);

        if (dataSO == null)
        {
            Debug.LogWarning($"[CardInventoryUI] CardDB에서 cardId({cardId})에 해당하는 카드를 찾을 수 없습니다.");
            return null;
        }

        InitDummyObjects();

        return new CardInstance(
            dataSO,
            dummyModifierSystem,
            default(IModifierOwner.UserType),
            dummyOwner
        );
    }

    // CardDB에서 ID로 CardDataSO 조회
    public CardDataSO GetCardDataSO(int cardId)
    {
        if (dbCardMap.Count == 0)
        {
            CacheCardDB();
        }

        dbCardMap.TryGetValue(cardId, out CardDataSO dataSO);
        return dataSO;
    }

    // 스크롤 설정 (인스펙터의 ScrollRect 이동 타입/가시성은 유지)
    private void SetupScrollView()
    {
        if (scrollRect == null)
            return;

        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.scrollSensitivity = 30f;
        scrollRect.inertia = true;
        scrollRect.decelerationRate = 0.135f;
    }

    // 카드 목록 전달
    public void SetCards(List<CardInstance> cards)
    {
        originalCards.Clear();
        currentCards.Clear();

        if (cards == null)
        {
            UpdateCardCount(0);
            RefreshCards();
            return;
        }

        originalCards.AddRange(cards);
        currentCards.AddRange(cards);

        UpdateCardCount(cards.Count);

        RefreshCards();
    }

    // 카드 개수 표시
    private void UpdateCardCount(int count)
    {
        if (cardCountText != null)
        {
            cardCountText.text = $"보유 카드 : {count}장";
        }
    }

    // 카드 화면 갱신
    public void RefreshCards()
    {
        ClearCards();

        if (cardPrefab == null)
        {
            Debug.LogError("Card Prefab이 연결되지 않았습니다.");
            return;
        }

        if (content == null)
        {
            Debug.LogError("Content가 연결되지 않았습니다.");
            return;
        }

        // GridLayoutGroup의 CellSize와 원본 카드 크기의 비율 계산
        float targetScale = 1f;
        if (content.TryGetComponent<GridLayoutGroup>(out GridLayoutGroup grid) && baseCardSize.x > 0f && baseCardSize.y > 0f)
        {
            float scaleX = grid.cellSize.x / baseCardSize.x;
            float scaleY = grid.cellSize.y / baseCardSize.y;
            targetScale = Mathf.Min(scaleX, scaleY);
        }

        foreach (CardInstance card in currentCards)
        {
            GameObject obj = Instantiate(cardPrefab, content);

            CardView cardView = obj.GetComponent<CardView>();

            if (cardView == null)
            {
                Debug.LogError("InventoryCard에 CardView가 없습니다.");
                Destroy(obj);
                continue;
            }

            cardView.Init(card);
            ShowCardFront(cardView);

            // 원본 비율을 유지하면서 Cell Size 크기에 맞춰 내부 자식 스케일 조정
            if (obj.transform.childCount > 0)
            {
                for (int i = 0; i < obj.transform.childCount; i++)
                {
                    obj.transform.GetChild(i).localScale = Vector3.one * targetScale;
                }
            }

            spawnedCards.Add(obj);
        }

        Canvas.ForceUpdateCanvases();

        RectTransform contentRect = content as RectTransform;

        if (contentRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(contentRect);
        }
    }

    // CardView의 m_FrontSide를 켜고 m_backSide를 꺼서 앞면만 표시
    private void ShowCardFront(CardView cardView)
    {
        FieldInfo frontField = typeof(CardView).GetField("m_FrontSide", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        FieldInfo backField = typeof(CardView).GetField("m_backSide", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        if (frontField != null && frontField.GetValue(cardView) is GameObject frontObj && frontObj != null)
        {
            frontObj.SetActive(true);
        }

        if (backField != null && backField.GetValue(cardView) is GameObject backObj && backObj != null)
        {
            if (backObj.TryGetComponent<Image>(out Image backImg))
                backImg.enabled = false;

            backObj.SetActive(false);
        }
    }

    // 기본 순서로 복원
    public void ResetOrder()
    {
        currentCards.Clear();
        currentCards.AddRange(originalCards);

        RefreshCards();
    }

    // 정렬된 카드 목록 적용
    public void ApplySortedCards(List<CardInstance> sortedCards)
    {
        if (sortedCards == null)
            return;

        currentCards.Clear();
        currentCards.AddRange(sortedCards);

        RefreshCards();
    }

    // 생성된 카드 UI 삭제
    private void ClearCards()
    {
        foreach (GameObject obj in spawnedCards)
        {
            if (obj != null)
                Destroy(obj);
        }

        spawnedCards.Clear();
    }

    // 원본 카드 목록 반환
    public List<CardInstance> GetOriginalCards()
    {
        return new List<CardInstance>(originalCards);
    }

    // 현재 카드 목록 반환
    public List<CardInstance> GetCurrentCards()
    {
        return new List<CardInstance>(currentCards);
    }
}