using DG.Tweening; // DOTween 네임스페이스를 반드시 추가

using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public partial class CardUISetter : MonoBehaviour//플레이어에게 카드 이동을 보여주기 위해 일하는 클래스
 
{
   


    [SerializeField] private GameObject hand;//내가 들고있는 카드를 이것의 자식으로 등록할것임.

    [SerializeField] private RectTransform graveIcon;  // 무덤 아이콘
    [SerializeField] private RectTransform deckIcon;   // 덱 아이콘

    [SerializeField] private RectTransform enemyGraveIcon;  // 무덤 아이콘
    [SerializeField] private RectTransform enemyDeckIcon;   // 덱 아이콘




    [SerializeField] private List<RectTransform> enemyBlockCardZones;//적가드존


    [SerializeField] private List<RectTransform> playerBlockCardZones;//플레이어가드존



    [SerializeField] private RectTransform PlayerAttackZone;//중앙에 있는 공격카드 위치
    [SerializeField] private RectTransform EnemyAttackZone;


    [SerializeField] private RectTransform graveContent;//무덤 창에 들어갈 카드들의 부모
    [SerializeField] private RectTransform deckContent;//덱 창에 들어갈 카드들의 부모
    [SerializeField] private TextMeshProUGUI logText;//로그텍스트

    [SerializeField] GameObject Card;//손패에 실존하는 카드 넣음(instantiate를 위해서)
    [SerializeField] GameObject viwerCard;//판넬(무덤창이나 덱창)창에 있을 카드 프리펩 넣음(instantiate를 위해서)

    [SerializeField] FSMManager fsmManager;

    List<CardView> playerHandCards;//게임상에 진짜로 나와있는 카드들중 손패 카드들을 여기다 기록(저장)합니다
    List<CardView> playerBlockCards;//플레이어 방어존 표현
    List<CardView> enemyHandCards;//플레이어 방어존 표현
    List<CardView> enemyBlockCards;//플레이어 방어존 표현
    
    public CardView attackCard;//중앙에 있는 공격카드 표현

    CardView currSelectedCard=null;//현재 선택중인 카드 오브젝트를 저장하기 위해



    [Header("Hand Input")]
    [SerializeField, Min(0.01f)] private float handDragHoldTime = 0.5f;
    [UnityEngine.Serialization.FormerlySerializedAs("defenseDoubleClickTime")]
    [SerializeField, Min(0.01f)] private float doubleClickInterval = 0.5f;
    [SerializeField, Range(0f, 1f)] private float handBoundaryViewportY = 0.23f;

    [Header("Hand Layout")]
    [SerializeField] private Vector2 handPosition = new Vector2(0f, 112f);
    [SerializeField, Min(0f)] private float playerHandLowerOffset = 8f;
    [SerializeField] private float playerHandVerticalOffset = -70f;
    [SerializeField, Min(0.1f)] private float handCardScale = 1.15f;
    [SerializeField, Min(1f)] private float handMaxWidth = 760f;
    [SerializeField, Min(1f)] private float handMinSpacing = 70f;
    [SerializeField, Range(0f, 60f)] private float handFanAngle = 14f;
    [SerializeField, Min(0f)] private float handFanCurvature = 24f;
    [SerializeField, Min(0f)] private float handHoverRise = 24f;

    private CardUseManager cardUseManager;
    private RectTransform handSpace;
    private Canvas handCanvas;
    private Rect handCanvasRect;
    private CardView hoveredHandCard;
    private CardView pressedHandCard;
    private CardView draggedHandCard;
    private float handPressStartedAt;
    private bool handPressActive;
    private CardInstance lastHandClick;
    private float lastHandClickTime;
    private Vector2 lastHandClickPosition;
    private bool handPressMatchesLastClick;
    private EventSystem handEventSystem;
    private PointerEventData handPointer;
    private readonly List<RaycastResult> handRaycasts = new List<RaycastResult>();
    private readonly List<Transform> handSiblings = new List<Transform>();
    private readonly List<Transform> handDrawOrder = new List<Transform>();
    private readonly object enemyHandMotion = new object();

    private void Awake()
    {
        playerHandCards = new List<CardView>();
        playerBlockCards = new List<CardView>(new CardView[playerBlockCardZones.Count]);
        enemyHandCards=new List<CardView>();
        enemyBlockCards = new List<CardView>(new CardView[enemyBlockCardZones.Count]);
        handSpace = hand.GetComponent<RectTransform>();
        handCanvas = hand.GetComponentInParent<Canvas>()?.rootCanvas;
        cardUseManager = FindAnyObjectByType<CardUseManager>();
        if (playerCombatProfile != null) playerProfileHome = playerCombatProfile.anchoredPosition;
        if (enemyCombatProfile != null) enemyProfileHome = enemyCombatProfile.anchoredPosition;
        if (combatPhaseLabel != null) phaseLabelHome = combatPhaseLabel.anchoredPosition;
    
    }
    private void OnEnable()//이벤트를 구독한다
    {






        EventBus.Subscribe<EventBus.UpdateDeck>(e_UpdateAllDeckViewer);

        EventBus.Subscribe<EventBus.UpdateGrave>(e_UpdateAllGraveViewer);

        EventBus.Subscribe<EventBus.LogUpdate>(e_LogUpdate);



        EventBus.Subscribe<EventBus.RelocateCardUI>(e_RelocateUICard);

        EventBus.Subscribe<EventBus.FSMChanged>(e_FSMchanged);
        EventBus.Subscribe<EventBus.PlayerDefenseSelectionChanged>(OnDefenseSelectionChanged);
    }




    private void OnDisable()//이벤트를 구독 해제한다
    {
    






        EventBus.Unsubscribe<EventBus.UpdateDeck>(e_UpdateAllDeckViewer);

        EventBus.Unsubscribe<EventBus.UpdateGrave>(e_UpdateAllGraveViewer);

        EventBus.Unsubscribe<EventBus.LogUpdate>(e_LogUpdate);



        EventBus.Unsubscribe<EventBus.RelocateCardUI>(e_RelocateUICard);

        EventBus.Unsubscribe<EventBus.FSMChanged>(e_FSMchanged);
        EventBus.Unsubscribe<EventBus.PlayerDefenseSelectionChanged>(OnDefenseSelectionChanged);
        DOTween.Kill(enemyHandMotion);
        CancelHandInput();
        CancelDefenseDrag();
        ClearDefenseFocus();
        ArrangeCombatProfiles(false);
    }


    void e_FSMchanged(EventBus.FSMChanged e)
    {
        CancelHandInput();
        CancelDefenseDrag();
        ClearDefenseFocus();
        if (e.curr is EnemyMainPhaseState or StartSettingState) setHandOrder.Clear();
        fieldPhase = e.curr;
        fieldLayoutDirty = true;
    }


    void e_RelocateUICard(EventBus.RelocateCardUI e)//하나의 카드를 어디에서 어디로 옮겨주는 것
    {

        CardView bufferCard = null;
        GameObject newCard = null;


          switch (e.from)//어디서 이동하는지 스위치 문 돌립니다.
            {
                case CommonClass.ZoneType.None:
                    //시작이 none이면 그냥 아무것도 안함
                    return;
                case CommonClass.ZoneType.HandZone:
                {
                    if(e.fromEntity==IModifierOwner.UserType.player)
                    {
                        foreach (var item in playerHandCards)
                        {
                            if (item.cardInstance == e.card)
                            {
                                bufferCard = item;

                                break;
                            }
                        }
                        if (bufferCard == null)
                        {
                            Debug.Log("뭔가 이상하다");
                        }
                        if (e.to == CommonClass.ZoneType.BlockZone&&e.toEntity==IModifierOwner.UserType.player)
                        {
                            foreach (CardView handCard in playerHandCards)
                                setHandOrder.TryAdd(handCard, setHandOrder.Count);
                        }
                        RemoveFromPlayerHand(bufferCard);

                    }
                    else if(e.fromEntity == IModifierOwner.UserType.enemy)
                    {
                        foreach (var item in enemyHandCards)
                        {
                            if (item.cardInstance == e.card)
                            {
                                bufferCard = item;
                                break;
                            }
                        }
                        if (bufferCard == null)
                        {
                            Debug.Log("뭔가 이상하다");
                        }
                        enemyHandCards.Remove(bufferCard);
                        ArrangeEnemyHand();
                    }
                   
                }
                    break;




                case CommonClass.ZoneType.BlockZone:

                if (e.fromEntity == IModifierOwner.UserType.player)
                {
                    bufferCard = RemoveFieldCard(playerBlockCards, e.card);
                }
                else if(e.fromEntity == IModifierOwner.UserType.enemy)
                {
                    bufferCard = RemoveFieldCard(enemyBlockCards, e.card);
                }

                break;

         


            case CommonClass.ZoneType.DeckZone:
                {
                    if (e.fromEntity == IModifierOwner.UserType.player)
                    {
                        newCard = Instantiate(Card, hand.transform);//새 카드 오브젝트를 만들어냄.
                        newCard.transform.position = deckIcon.transform.position;//그 카드는 덱 아이콘에 일단 배치시킴
                        CardView cardcomp = newCard.GetComponent<CardView>();
                        cardcomp.Init(e.card);//카드so와 카드 인스턴스 클래스 정보 전달
                        bufferCard = cardcomp;

                    }
                    else if(e.fromEntity == IModifierOwner.UserType.enemy)
                    {
                        newCard = Instantiate(Card, hand.transform);//새 카드 오브젝트를 만들어냄.
                        newCard.transform.position = enemyDeckIcon.transform.position;
                        CardView cardcomp = newCard.GetComponent<CardView>();
                        cardcomp.Init(e.card);//카드so와 카드 인스턴스 클래스 정보 전달
                        bufferCard = cardcomp;
                    }
                     
                }
                break;
                case CommonClass.ZoneType.GraveZone:
                {
                    if (e.fromEntity == IModifierOwner.UserType.player)
                    {
                        newCard = Instantiate(Card, hand.transform);//새 카드 오브젝트를 만들어냄.
                        newCard.transform.position = graveIcon.transform.position;//그 카드는 무덤 아이콘에 일단 배치시킴
                        CardView cardcomp = newCard.GetComponent<CardView>();
                        cardcomp.Init(e.card);//카드so와 카드 인스턴스 클래스 정보 전달
                        bufferCard = cardcomp;
                    }
                    else if (e.fromEntity == IModifierOwner.UserType.enemy)
                    {
                        newCard = Instantiate(Card, hand.transform);//새 카드 오브젝트를 만들어냄.
                        newCard.transform.position = enemyGraveIcon.transform.position;
                        CardView cardcomp = newCard.GetComponent<CardView>();
                        cardcomp.Init(e.card);//카드so와 카드 인스턴스 클래스 정보 전달
                        bufferCard = cardcomp;
                    }


                  
                }
                    break;
               
               
               
             
   
            case CommonClass.ZoneType.AttackZone:
                {
                    if (attackCard?.cardInstance == e.card)
                    {
                        bufferCard = attackCard;
                        bufferCard.ReleaseFieldPose();
                        attackCard = null;
                        fieldLayoutDirty = true;
                    }
                    else
                    {
                        Debug.LogWarning("뭔가이상하다");
                    }

                }
                break;
        }
        
        if (bufferCard == null)
        {
            return;
        }
        bufferCard.selected = false;

            switch (e.to)//도착지가 어디인가
            {
                case CommonClass.ZoneType.None:
                    //도착이 none이면 그냥 아무것도 안함
                    return;
                case CommonClass.ZoneType.HandZone:
                    {
                    if (e.fromEntity == IModifierOwner.UserType.player)
                    {
                        bufferCard.AttackMod = false;
                        bufferCard.SetPlayerHandCard(true);
                        bufferCard.isFront = true;
                        RestoreHandPosition(bufferCard);
                        ArrangePlayerHand();
                    }
                    else if(e.fromEntity == IModifierOwner.UserType.enemy)
                    {
                        bufferCard.AttackMod = false;
                        bufferCard.isFront = false;
                        bufferCard.clickAble = false;
                        enemyHandCards.Add(bufferCard);
                        ArrangeEnemyHand();
                    }
                    }
                    break;
           
            case CommonClass.ZoneType.BlockZone:
                if (e.fromEntity == IModifierOwner.UserType.player)
                {
                    bufferCard.AttackMod = false;
                    bufferCard.isFront = true;
                    bufferCard.BindDefenseInput(this);
                    PlaceFieldCard(playerBlockCards, bufferCard, requestedSetSlot);
                }
                else if (e.fromEntity == IModifierOwner.UserType.enemy)
                {
                    bufferCard.AttackMod = false;
                    bufferCard.isFront = false;
                    bufferCard.clickAble = false;
                    PlaceFieldCard(enemyBlockCards, bufferCard, -1);
                }
                    break;
          
            case CommonClass.ZoneType.DeckZone:
                    {
                    if (e.fromEntity == IModifierOwner.UserType.player)
                    {

                        bufferCard.selected = false;
                        bufferCard.isFront = true;
                        bufferCard.clickAble = false;
                        bufferCard.clearMod = true;



                        bufferCard.transform.DOMove(deckIcon.transform.position, 0.7f)
                            .OnComplete(() => Destroy(bufferCard.gameObject));
                    }
                    else if (e.fromEntity == IModifierOwner.UserType.enemy)
                    {
                        bufferCard.clickAble = false;
                        bufferCard.isFront = false;
                        bufferCard.selected = false;
                        bufferCard.clickAble = false;
                        bufferCard.clearMod = true;



                        bufferCard.transform.DOMove(enemyDeckIcon.transform.position, 0.7f)
                            .OnComplete(() => Destroy(bufferCard.gameObject));
                    }
                    }
                    break;

          
            case CommonClass.ZoneType.GraveZone:
                    {
                    if (e.fromEntity == IModifierOwner.UserType.player)
                    {
                        bufferCard.selected = false;
                        bufferCard.isFront = true;
                        bufferCard.clickAble = false;
                        bufferCard.clearMod = true;



                        bufferCard.transform.DOMove(graveIcon.transform.position, 0.7f)
                            .OnComplete(() => Destroy(bufferCard.gameObject));
                    }
                    else if (e.fromEntity == IModifierOwner.UserType.enemy)
                    {
                        bufferCard.clickAble = false;
                        bufferCard.isFront = false;
                        bufferCard.selected = false;
                        bufferCard.clickAble = false;
                        bufferCard.clearMod = true;



                        bufferCard.transform.DOMove(enemyGraveIcon.transform.position, 0.7f)
                            .OnComplete(() => Destroy(bufferCard.gameObject));
                    }
                    }
                    break;

            case CommonClass.ZoneType.AttackZone:
                bufferCard.AttackMod = true;
                bufferCard.isFront = true;
                bufferCard.clickAble = false;
                attackCard = bufferCard;
                fieldLayoutDirty = true;
                break;
        }
    }

    void ArrangeCardAsList(List<CardView> cards, RectTransform left, RectTransform right)
    {
        if (cards.Count == 0) return;

        for (int i = 0; i < cards.Count; i++)
        {
            float t = cards.Count == 1 ? 0.5f : (float)i / (cards.Count - 1);

            // x는 left~right 사이에 균등 분배, y는 고정
            Vector3 newPos = Vector3.Lerp(left.position, right.position, t);

            // 가운데 기준으로 -1 ~ 1 범위
            float normalizedT = t * 2f - 1f;


            cards[i].transform.DOMove(newPos, 0.5f);
            cards[i].transform.DORotate(new Vector3(0f, 0f, 0f), 0.5f);
        }
    }

    public Vector3 GetWorldPositionFromUI(RectTransform uiElement)//캔버스 좌표를 주면 월드 좌표상 어디로 가야 거기로 가는 것 처럼 보이는지 알려준다.
    {
        // Overlay는 스크린 좌표 = UI 좌표 그대로
        Vector3 screenPos = RectTransformUtility.WorldToScreenPoint(null,uiElement.position);
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(screenPos);
        worldPos.z = 0f;
        return worldPos;
    }

    private void LateUpdate()
    {
        UpdateFieldPresentation();
        if (handCanvas == null) return;

        Rect canvasRect = ((RectTransform)handCanvas.transform).rect;
        if (canvasRect != handCanvasRect)
        {
            handCanvasRect = canvasRect;
            fieldLayoutDirty = true;
            ArrangePlayerHand();
            ArrangeEnemyHand(animate: false);
        }

        if (EventSystem.current == null || !Application.isFocused)
        {
            if (handPressActive || hoveredHandCard != null || currSelectedCard != null)
                CancelHandInput();
            return;
        }

        Vector2 pointer = Input.mousePosition;
        bool pressed = Input.GetMouseButtonDown(0);
        if (pressed && focusedDefenseCard != null) UpdateDefenseFocus(pointer);

        UpdateHandInput(pointer, Time.unscaledTime, pressed, Input.GetMouseButton(0),
                        Input.GetMouseButtonUp(0), Input.GetMouseButtonDown(1));
    }

    private void UpdateHandInput(Vector2 pointerPosition, float now, bool pressed, bool held, bool released, bool rightPressed)
    {
        if (!ReferenceEquals(currSelectedCard, null) && !IsAvailableHandCard(currSelectedCard))
            ClearHandSelection();

        UpdateHandHit(pointerPosition, out CardView hitCard, out bool isDropSurface);

        if (rightPressed && !handPressActive)
        {
            CardView chargedCard = currSelectedCard != null ? currSelectedCard : hitCard;
            if (chargedCard != null)
                EventBus.Publish(new EventBus.CardRightClickedEvent { card = chargedCard });
            if (!IsAvailableHandCard(hitCard))
                hitCard = null;
        }

        if (pressed && !isDropSurface) ClearHandClickHistory();
        if (pressed && isDropSurface && CanUseHand())
        {
            CardView card = currSelectedCard != null ? currSelectedCard : hitCard;
            if (IsAvailableHandCard(card))
            {
                pressedHandCard = card;
                float clickSlop = EventSystem.current.pixelDragThreshold;
                bool sameScreenClick = (pointerPosition - lastHandClickPosition).sqrMagnitude <= clickSlop * clickSlop;
                handPressMatchesLastClick = currSelectedCard == card && card.cardInstance == lastHandClick &&
                    (hitCard == null || hitCard == card || sameScreenClick);
                handPressStartedAt = now;
                handPressActive = true;
            }
        }

        float heldTime = now - handPressStartedAt;
        if (handPressActive)
        {
            if (!IsAvailableHandCard(pressedHandCard) || !CanUseHand())
            {
                CancelHandInput();
                return;
            }

            if (heldTime > handDragHoldTime && draggedHandCard == null)
            {
                ClearHandClickHistory();
                draggedHandCard = pressedHandCard;
                if (currSelectedCard != draggedHandCard)
                    cardUseManager?.SelectEnergyForHandCard(draggedHandCard.cardInstance);

                currSelectedCard = draggedHandCard;
                draggedHandCard.SetHandSelected(true);
                draggedHandCard.SetRaisedRenderOrder(true);
                SetHoveredHandCard(null);
                ArrangePlayerHand();
            }

            MoveHandCardToPointer(pointerPosition);

            if (rightPressed && draggedHandCard != null)
            {
                CardView chargedCard = draggedHandCard;
                EventBus.Publish(new EventBus.CardRightClickedEvent { card = chargedCard });
                // Accepted charges relocate the card and reset the press synchronously.
                if (!IsAvailableHandCard(chargedCard))
                {
                    ResetHandPress();
                    ClearHandSelection();
                    ArrangePlayerHand();
                    return;
                }
            }

            if (released)
            {
                CardView droppedCard = draggedHandCard != null ? draggedHandCard : currSelectedCard;
                CardView clickedCard = pressedHandCard;
                bool doubleClick = handPressMatchesLastClick && draggedHandCard == null &&
                    now - lastHandClickTime <= doubleClickInterval;
                ResetHandPress();

                if (droppedCard != null)
                {
                    ClearHandClickHistory();
                    if (!doubleClick || !TryUseDoubleClickedHandCard(droppedCard, pointerPosition))
                        ReleaseHandCard(droppedCard, pointerPosition);
                }
                else if (IsAvailableHandCard(clickedCard))
                {
                    currSelectedCard = clickedCard;
                    lastHandClick = clickedCard.cardInstance;
                    lastHandClickTime = now;
                    lastHandClickPosition = pointerPosition;
                    clickedCard.SetHandSelected(true);
                    clickedCard.SetRaisedRenderOrder(true);
                    cardUseManager?.SelectEnergyForHandCard(clickedCard.cardInstance);
                    ArrangePlayerHand();
                }
            }
            else if (!held)
            {
                CancelHandInput();
            }

            MoveHandCardToPointer(pointerPosition);
            return;
        }

        // Keep hover stable if raising the card uncovered the pointer.
        if (isDropSurface && IsAvailableHandCard(hoveredHandCard) &&
            hitCard != hoveredHandCard && IsOverHandBase(hoveredHandCard, pointerPosition))
            hitCard = hoveredHandCard;
        SetHoveredHandCard(hitCard);
        MoveHandCardToPointer(pointerPosition);
    }

    private bool CanUseHand()
    {
        GameState phase = fsmManager.GetCurrState();
        return phase is PlayerMainPhaseState || phase is PlayerSettingBlockPhaseState;
    }

    private bool IsAvailableHandCard(CardView card)
    {
        return card != null && card.isActiveAndEnabled && card.clickAble &&
               card.IsPlayerHandCard && playerHandCards.Contains(card);
    }

    private void ReleaseHandCard(CardView card, Vector2 pointerPosition)
    {
        Rect viewport = handCanvas.pixelRect;
        if (viewport.Contains(pointerPosition))
        {
            int slot = GetPlayerSlotAt(pointerPosition, HandCamera);
            bool setInSlot = slot >= 0 && (fsmManager.GetCurrState() is PlayerSettingBlockPhaseState ||
                                           card.cardInstance.GetCardType() is CardDataSO.CardType.Block);
            float boundary = GetHandDropBoundary(viewport);
            if ((setInSlot || pointerPosition.y > boundary) && TryUseHandCard(card, setInSlot ? slot : -1))
                return;
        }

        ClearHandSelection();
    }

    private bool TryUseDoubleClickedHandCard(CardView card, Vector2 pointerPosition)
    {
        if (!handCanvas.pixelRect.Contains(pointerPosition)) return false;

        // An explicit slot drop keeps its normal validation and uses that slot.
        int slot = GetPlayerSlotAt(pointerPosition, HandCamera);
        GameState phase = fsmManager.GetCurrState();
        if (slot >= 0 && (phase is PlayerSettingBlockPhaseState ||
                          card.cardInstance.GetCardType() is CardDataSO.CardType.Block))
            return false;

        bool canQuickUse = phase is PlayerSettingBlockPhaseState ||
                           phase is PlayerMainPhaseState && card.cardInstance.GetCardType() is CardDataSO.CardType.Attack;
        if (!canQuickUse) return false;
        if (!TryUseHandCard(card)) ClearHandSelection();
        return true;
    }

    private void ClearHandClickHistory()
    {
        lastHandClick = null;
        handPressMatchesLastClick = false;
    }

    private float GetHandDropBoundary(Rect viewport)
    {
        float limit = viewport.yMin + viewport.height * handBoundaryViewportY;
        for (int i = 0; i < playerHandCards.Count; i++)
        {
            GetHandPose(playerHandCards, i, false, out Vector3 position, out float angle);
            Vector2 half = playerHandCards[i].FaceFrame.rect.size * (handCardScale * 0.5f);
            float radians = angle * Mathf.Deg2Rad;
            float upperEdge = half.x * Mathf.Abs(Mathf.Sin(radians)) + half.y * Mathf.Cos(radians);
            Vector3 edge = handSpace.TransformPoint(position + Vector3.up * upperEdge);
            limit = Mathf.Max(limit, RectTransformUtility.WorldToScreenPoint(HandCamera, edge).y);
        }
        return limit;
    }

    private bool TryUseHandCard(CardView card, int slot = -1)
    {
        if (!IsAvailableHandCard(card) || cardUseManager == null) return false;
        if (slot >= 0 && playerBlockCards[slot] != null) return false;

        requestedSetSlot = slot;
        try
        {
            return cardUseManager.TryUsePlayerHandCard(card.cardInstance);
        }
        finally
        {
            requestedSetSlot = -1;
        }
    }

    private void ResetHandPress()
    {
        handPressActive = false;
        handPressMatchesLastClick = false;
        pressedHandCard = null;
        draggedHandCard = null;
    }

    private void ClearHandSelection()
    {
        ClearHandClickHistory();
        CardView selectedCard = currSelectedCard;
        currSelectedCard = null;
        if (selectedCard == null) return;

        selectedCard.SetHandSelected(false);
        selectedCard.SetRaisedRenderOrder(false);
        ArrangePlayerHand();
    }

    private void CancelHandInput()
    {
        ResetHandPress();
        SetHoveredHandCard(null);
        ClearHandSelection();
        ArrangePlayerHand();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused && isActiveAndEnabled) CancelCardInput();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused && isActiveAndEnabled) CancelCardInput();
    }

    private void CancelCardInput()
    {
        CancelHandInput();
        CancelDefenseDrag();
        ClearDefenseFocus();
    }

    private Camera HandCamera => handCanvas.renderMode == RenderMode.ScreenSpaceOverlay
        ? null : handCanvas.worldCamera;

    private void UpdateHandHit(Vector2 position, out CardView hitCard, out bool isDropSurface)
    {
        hitCard = null;
        isDropSurface = false;
        if (!handCanvas.pixelRect.Contains(position) || draggedHandCard != null) return;

        GameObject target = RaycastCardSurface(position);
        CardView hit = target != null ? target.GetComponentInParent<CardView>() : null;
        bool hitsControl = target != null &&
            (target.GetComponentInParent<Selectable>() != null ||
             ExecuteEvents.GetEventHandler<IPointerClickHandler>(target) != null ||
             ExecuteEvents.GetEventHandler<IPointerDownHandler>(target) != null ||
             ExecuteEvents.GetEventHandler<IDragHandler>(target) != null);
        if (IsAvailableHandCard(hit)) hitCard = hit;
        isDropSurface = hit != null || !hitsControl;
    }

    private GameObject RaycastCardSurface(Vector2 position)
    {
        if (handEventSystem != EventSystem.current)
        {
            handEventSystem = EventSystem.current;
            handPointer = new PointerEventData(handEventSystem);
        }

        handPointer.Reset();
        handPointer.position = position;
        handEventSystem.RaycastAll(handPointer, handRaycasts);
        foreach (RaycastResult raycast in handRaycasts)
        {
            if (currSelectedCard != null && raycast.gameObject.GetComponentInParent<CardView>() == currSelectedCard)
                continue;
            return raycast.gameObject;
        }
        return null;
    }

    private bool IsOverHandBase(CardView card, Vector2 pointerPosition)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(handSpace, pointerPosition, HandCamera, out Vector2 point))
            return false;

        GetHandPose(playerHandCards, playerHandCards.IndexOf(card), false, out Vector3 position, out float angle);
        Vector3 cardPoint = Quaternion.Euler(0f, 0f, -angle) * ((Vector3)point - position);
        return card.FaceFrame.rect.Contains((Vector2)cardPoint / handCardScale);
    }

    private void SetHoveredHandCard(CardView card)
    {
        if (hoveredHandCard == card) return;

        if (hoveredHandCard != null)
            hoveredHandCard.HideHoverDetails();
        hoveredHandCard = card;
        if (hoveredHandCard != null)
            hoveredHandCard.ShowHoverDetails();
        ArrangePlayerHand();
    }

    private void MoveHandCardToPointer(Vector2 pointerPosition)
    {
        CardView trackedCard = draggedHandCard != null ? draggedHandCard : currSelectedCard;
        if (trackedCard == null) return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(handSpace, pointerPosition, HandCamera, out Vector2 point))
        {
            trackedCard.transform.localPosition = point;
            trackedCard.transform.localRotation = Quaternion.identity;
        }
    }

    private void GetHandPose(List<CardView> cards, int index, bool isEnemy, out Vector3 position, out float angle)
    {
        RectTransform canvasSpace = (RectTransform)handCanvas.transform;
        Rect canvasRect = canvasSpace.rect;
        float inward = isEnemy ? -1f : 1f;
        int gaps = cards.Count - 1;
        float offset = index - gaps * 0.5f;
        float fanOffset = offset / Mathf.Max(2f, gaps * 0.5f);

        Vector2 frame = cards[index].FaceFrame.rect.size * handCardScale;
        float width = Mathf.Min(handMaxWidth, canvasRect.width - Mathf.Abs(handPosition.x) * 2f);
        float preferredSpacing = Mathf.Max(handMinSpacing, frame.x * 0.85f);
        float fittingSpacing = gaps == 0 ? 0f : Mathf.Max(0f, (width - frame.x) / gaps);
        float spacing = Mathf.Min(preferredSpacing, fittingSpacing);
        float fanAmount = Mathf.InverseLerp(handMinSpacing * 0.5f, handMinSpacing, spacing);
        angle = -inward * fanOffset * handFanAngle * fanAmount;

        float angleRad = Mathf.Abs(angle) * Mathf.Deg2Rad;
        float horizontalExtent = (frame.x * Mathf.Cos(angleRad) + frame.y * Mathf.Sin(angleRad)) * 0.5f;
        float verticalExtent = (frame.x * Mathf.Sin(angleRad) + frame.y * Mathf.Cos(angleRad)) * 0.5f;
        float x = canvasRect.center.x + handPosition.x + offset * spacing;
        float minX = Mathf.Max(canvasRect.xMin, canvasRect.center.x + handPosition.x - width * 0.5f);
        float maxX = Mathf.Min(canvasRect.xMax, canvasRect.center.x + handPosition.x + width * 0.5f);
        if (maxX - minX >= 2f * horizontalExtent)
            x = Mathf.Clamp(x, minX + horizontalExtent, maxX - horizontalExtent);
        else
            x = (minX + maxX) * 0.5f;
        float edgeY = isEnemy ? canvasRect.yMax : canvasRect.yMin;
        float lowerOffset = playerHandLowerOffset;
        float inset = Mathf.Max(0f, handPosition.y - handFanCurvature * fanOffset * fanOffset - lowerOffset);
        float y = edgeY + inward * (verticalExtent + inset);
        y += inward * playerHandVerticalOffset;
        Vector3 world = canvasSpace.TransformPoint(new Vector3(x, y, 0f));
        position = handSpace.InverseTransformPoint(world);
    }

    private void ArrangePlayerHand()
    {
        if (handCanvas == null || playerHandCards == null) return;

        handDrawOrder.Clear();
        for (int i = 0; i < playerHandCards.Count; i++)
        {
            CardView card = playerHandCards[i];
            if (card == null) continue;
            card.transform.localScale = new Vector3(handCardScale, handCardScale, 1f);

            if (card != draggedHandCard && card != currSelectedCard)
            {
                GetHandPose(playerHandCards, i, false, out Vector3 position, out float angle);
                if (card == hoveredHandCard)
                {
                    position.y += handHoverRise;
                    angle = 0f;
                }

                card.transform.localPosition = position;
                card.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            }

            if (card != currSelectedCard && card != hoveredHandCard && card != draggedHandCard)
                handDrawOrder.Insert(0, card.transform);
        }

        if (hoveredHandCard != null && hoveredHandCard != currSelectedCard && hoveredHandCard != draggedHandCard)
            handDrawOrder.Add(hoveredHandCard.transform);
        if (currSelectedCard != null && currSelectedCard != draggedHandCard)
            handDrawOrder.Add(currSelectedCard.transform);
        if (draggedHandCard != null)
            handDrawOrder.Add(draggedHandCard.transform);

        // Reorder only slots occupied by player hand cards in the shared card parent.
        handSiblings.Clear();
        int nextCard = 0;
        foreach (Transform child in handSpace)
            handSiblings.Add(handDrawOrder.Contains(child) ? handDrawOrder[nextCard++] : child);

        for (int i = 0; i < handSiblings.Count; i++)
        {
            if (handSiblings[i].GetSiblingIndex() != i)
                handSiblings[i].SetSiblingIndex(i);
        }
    }

    private void ArrangeEnemyHand(bool animate = true)
    {
        if (handCanvas == null) return;

        DOTween.Kill(enemyHandMotion);
        for (int i = 0; i < enemyHandCards.Count; i++)
        {
            CardView card = enemyHandCards[i];
            card.transform.localScale = new Vector3(handCardScale, handCardScale, 1f);
            GetHandPose(enemyHandCards, i, true, out Vector3 position, out float angle);
            var rotation = new Vector3(0f, 0f, angle);
            if (animate)
            {
                card.transform.DOLocalMove(position, 0.5f).SetId(enemyHandMotion);
                card.transform.DOLocalRotate(rotation, 0.5f).SetId(enemyHandMotion);
            }
            else
            {
                card.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(rotation));
            }
        }
    }

    private void RemoveFromPlayerHand(CardView card)
    {
        if (card == null) return;

        bool interruptedPress = card == pressedHandCard || card == draggedHandCard;
        if (interruptedPress)
            ResetHandPress();
        if (card.cardInstance == lastHandClick) ClearHandClickHistory();
        if (card == currSelectedCard)
            currSelectedCard = null;
        if (card == hoveredHandCard)
            hoveredHandCard = null;

        playerHandCards.Remove(card);
        card.SetRaisedRenderOrder(false);
        card.SetPlayerHandCard(false);
        if (interruptedPress)
            ClearHandSelection();
        ArrangePlayerHand();
    }

    void e_LogUpdate(EventBus.LogUpdate e)
    {
        if(logText != null)
        {
            logText.text = e.log;
        }
    }
   
    void e_UpdateAllGraveViewer(EventBus.UpdateGrave e)//무덤 창 업데이트. 정렬은 안함
    {
        GameObject makedCard;


        if (graveContent==null)
        {
            Debug.Log("뭔가 잘못됨");
            return;
        }

        for(int i=graveContent.childCount-1  ;  i>=0  ;  i--)//기존에 있던 카드들을 제거
        {
            Destroy(graveContent.GetChild(i).gameObject);
        }

        foreach (var item in e.cards)//카드 데이터 메니저를 참고해서 새로 만든다. 이건 이벤트 버스로 데이터를 받는것으로 수정예정
        {
           makedCard = Instantiate(viwerCard, graveContent);

            makedCard.GetComponent<CardView>()?.Init( item);
          
        }



    }
 

    void e_UpdateAllDeckViewer(EventBus.UpdateDeck e)//덱 창 업데이트. 정렬은 안함
    {
        GameObject makedCard;


        if ( deckContent == null)
        {
            Debug.Log("뭔가 잘못됨");
            return;
        }

        for (int i = deckContent.childCount - 1; i >= 0; i--)//기존에 있던 카드들을 제거
        {
            Destroy(deckContent.GetChild(i).gameObject);
        }

        foreach (var item in e.cards)//카드 데이터 메니저를 참고해서 새로 만든다. 이건 이벤트 버스로 데이터를 받는것으로 수정예정
        {
            makedCard = Instantiate(viwerCard, deckContent);

            makedCard.GetComponent<CardView>()?.Init( item);
        }

    }
  

   

}
