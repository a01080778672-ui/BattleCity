using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening; 
using static EventBus;


/*
 
    IPointerClickHandler,    // 클릭
    IPointerEnterHandler,    // 마우스 올라왔을 때
    IPointerExitHandler,     // 마우스 나갔을 때
    IPointerDownHandler,     // 누르는 순간
    IPointerUpHandler,       // 떼는 순간
    IDragHandler,            // 드래그 중
    IBeginDragHandler,       // 드래그 시작
    IEndDragHandler          // 드래그 끝
 
 */

public class CardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler     //카드 하나하나마다 부착될 카드 컴포넌트이다.
{



    enum CardType
    {
        handCard,
        viewerCard
    }
    [SerializeField] CardType cardtype;


    [SerializeField] GameObject cardCostParent;
    [SerializeField] TextMeshProUGUI CardNameText;
    [SerializeField] TextMeshProUGUI CardTypeText;
    [SerializeField] TextMeshProUGUI cardEffectText;
    [SerializeField] TextMeshProUGUI BottomDamageNumberText;
    [SerializeField] TextMeshProUGUI BottomPowerNumbercardEffectText;

    [SerializeField] Transform selectedPos;//카드가 선택되어 약간 위로 가야할때의 위치
    [SerializeField] Transform oriPos;//일반 위치


    [SerializeField] GameObject m_Card;//보이는 카드 자체를 말함
    [SerializeField] GameObject m_FrontSide;//앞면
    [SerializeField] GameObject m_backSide;//카드의 뒷면
    [SerializeField] GameObject m_RedcostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_BluecostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_BlackcostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_GraycostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_GreencostIcon;
    [SerializeField] GameObject m_WhitecostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_NoColorcostIcon;




    [SerializeField] Image illustration;//일러스트 부분


    public CardInstance cardInstance { get; private set; }//카드 인스턴스 클래스를 has a 함

    public bool clickAble;
    public bool IsPlayerHandCard { get; private set; }

    private static CardView detailCard;
    private Outline handSelectionOutline;
    private CardUISetter defenseInput;
    [Header("Pending Card Highlight")]
    [SerializeField, Range(0f, 1f)] private float pendingShadeAlpha = 0.7f;
    [SerializeField, Min(0f)] private float pendingBorderWidth = 6f;

    private Outline defenseOutline;
    private RectTransform pendingHighlight;
    private Image pendingShade;
    private readonly Image[] pendingBorders = new Image[4];
    private Canvas raisedCanvas;
    private GraphicRaycaster raisedRaycaster;

    public RectTransform FaceFrame => (RectTransform)m_FrontSide.transform.GetChild(0);
    private CanvasGroup defenseDragRaycasts;
    private bool defenseDragPreviousRaycasts;
    private bool hasFieldPose;
    private Vector3 fieldTargetPosition;
    private Vector2 fieldTargetSize;
    private bool defenseLiftActive;
    private Vector2 defenseVisualOrigin;
    private float defenseLiftPixels;
    private Camera defenseCamera;


    private bool CLEARMOD_DO_NOT_USE = false;

    public bool clearMod
    {
        get
        {
            return CLEARMOD_DO_NOT_USE;
        }

        set
        {

            if (cardtype is CardType.viewerCard) return;
            CLEARMOD_DO_NOT_USE = value;


            reSizeCard(0.5f);

        }

    }




    private bool HOVERMOD_DO_NOT_USE = false;
    public bool HoverMod
    {
        get
        {
            return HOVERMOD_DO_NOT_USE;
        }

        set
        {

            if (cardtype is CardType.viewerCard) return;
            HOVERMOD_DO_NOT_USE = value;


            reSizeCard(0.1f);

        }

    }

    private bool ATTACKMOD_DO_NOT_USE = false;
    public bool AttackMod //카드를 축소하거나 확대하기 위해서 사용하기위해 만들려했으나 사용하지 않음.
    {
        get
        {
            return ATTACKMOD_DO_NOT_USE;
        }
        set
        {
            if (cardtype is CardType.viewerCard) return;



            ATTACKMOD_DO_NOT_USE = value;



            reSizeCard(0.5f);
        }
    }


    private bool SELECTED_DO_NOT_USE = false;
    public bool selected
    {//참일시 카드가 살짝 위로 감
        get
        {
            return SELECTED_DO_NOT_USE;
        }
        set
        {
            if (IsPlayerHandCard || SELECTED_DO_NOT_USE == value || cardtype == CardType.viewerCard) return;
            if (clickAble == false) return;

            SELECTED_DO_NOT_USE = value;

            if (value == true)//여기로 왔다면 거짓->참 이 되었을것.
            {
                m_Card.transform.localPosition = new Vector3(0, 0, 0);
                m_Card.transform.DOLocalMove(new Vector3(0, 20f, 0), 0.2f);




                HoverMod = false;
            }
            else if (value == false)
            {
                m_Card.transform.DOLocalMove(new Vector3(0, 0, 0), 0.2f);



            }


        }
    }//프로퍼티를 이용해,함수가 true가 되거나 false가 될때 특정한 로직을 같이 곁들어 실행하도록 강제할 수 있다

    private bool ISFRONT_DO_NOT_USE = false;
    public bool isFront //카드 회전 연출용
    {
        get
        {
            return cardtype == CardType.viewerCard || ISFRONT_DO_NOT_USE;
        }
        set
        {
            if (ISFRONT_DO_NOT_USE == value || cardtype == CardType.viewerCard || m_backSide == null) return;

            if (value == true)//여기오면 앞으로 뒤집기
            {
                RectTransform rect = m_Card.GetComponent<RectTransform>();

                Image backImg = m_backSide.GetComponent<Image>();


                rect.DOLocalRotate(new Vector3(0, 90, 0), 0.25f).OnComplete(() => { backImg.enabled = false; rect.DOLocalRotate(new Vector3(0, 0, 0), 0.25f); });


            }
            else//여기오면 뒤로 뒤집기
            {
                RectTransform rect = m_Card.GetComponent<RectTransform>();

                Image backImg = m_backSide.GetComponent<Image>();

                rect.DOLocalRotate(new Vector3(0, 90, 0), 0.25f).OnComplete(() => { backImg.enabled = true; rect.DOLocalRotate(new Vector3(0, 0, 0), 0.25f); });
            }


            ISFRONT_DO_NOT_USE = value;
        }
    }

    void reSizeCard(float speed)
    {
        if (hasFieldPose) return;
        float finalSize = 1.0f;
        if (HoverMod) finalSize *= 1.3f;
        if (AttackMod) finalSize *= 1.65f;  // 배경 일러스트 수정으로 인해 공격 카드 사용 시 커지는 비율 수정 (2.0 -> 1.65)



        if (clearMod) finalSize = 0.1f;


        transform.DOScale(Vector3.one * finalSize, speed);
    }

    private void OnEnable()
    {
        EventBus.Subscribe<EventBus.FSMChanged>(e_FSMchanged);
        EventBus.Subscribe<EventBus.CardBuffChanged>(e_BuffChanged);
        EventBus.Subscribe<EventBus.EntityBuffChanged>(e_BuffChanged);

    }

    private void OnDestroy()
    {
        transform.DOKill();
        if (m_Card != null) m_Card.transform.DOKill();
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe<EventBus.FSMChanged>(e_FSMchanged);
        EventBus.Unsubscribe<EventBus.CardBuffChanged>(e_BuffChanged);
        EventBus.Unsubscribe<EventBus.EntityBuffChanged>(e_BuffChanged);
        HideHoverDetails();
    }

    void e_FSMchanged(EventBus.FSMChanged e)
    {
        this.selected = false; //상태 변이때마다 선택한 것을 취소시키기로 함.
    }
    void e_BuffChanged(EventBus.EntityBuffChanged e)
    {
        if (cardInstance != null && e.entity == cardInstance.owner)
        {
            Init(this.cardInstance);
        }
    }

    void e_BuffChanged(EventBus.CardBuffChanged e)
    {
        if (e.card == this.cardInstance)
        {
            Init(this.cardInstance);
        }
    }



    public void SetPlayerHandCard(bool inHand)
    {
        if (IsPlayerHandCard == inHand) return;
        HideHoverDetails();
        IsPlayerHandCard = inHand;
        SetHandSelected(false);
        if (inHand)
        {
            m_Card.transform.DOKill();
            m_Card.transform.localPosition = Vector3.zero;
            m_Card.transform.localRotation = Quaternion.identity;
            HOVERMOD_DO_NOT_USE = false;
            transform.DOKill();
            transform.localScale = Vector3.one;
        }
    }

    public void SetHandSelected(bool value)
    {
        SELECTED_DO_NOT_USE = value;
        if (value && handSelectionOutline == null)
        {
            Graphic background = m_FrontSide.transform.GetChild(0).GetComponent<Graphic>();
            if (background != null)
            {
                handSelectionOutline = background.gameObject.AddComponent<Outline>();
                handSelectionOutline.effectColor = new Color(1f, 0.79f, 0.25f, 1f);
                handSelectionOutline.effectDistance = new Vector2(3f, 3f);
            }
        }

        if (handSelectionOutline != null)
            handSelectionOutline.enabled = value;
    }

    public void ShowHoverDetails()
    {
        if (!isFront || cardInstance == null || detailCard == this) return;
        if (detailCard != null) detailCard.HideHoverDetails();

        detailCard = this;
        EventBus.Publish(new CardMouseIn { card = this });
    }

    public void HideHoverDetails()
    {
        if (detailCard != this) return;

        detailCard = null;
        EventBus.Publish(new CardMouseOut { card = this });
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!clickAble || IsPlayerHandCard) return;

        ShowHoverDetails();
        if (cardtype == CardType.handCard && !selected)
            HoverMod = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (IsPlayerHandCard) return;

        HideHoverDetails();
        if (clickAble && cardtype == CardType.handCard)
            HoverMod = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!clickAble || IsPlayerHandCard || cardtype != CardType.handCard) return;

        if (eventData.button == PointerEventData.InputButton.Left)
            EventBus.Publish(new CardLeftClickedEvent { card = this });
        else if (eventData.button == PointerEventData.InputButton.Right)
            EventBus.Publish(new CardRightClickedEvent { card = this });
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left)
            defenseInput?.ClickDefenseCard(this, Time.unscaledTime);
    }

    public void BindDefenseInput(CardUISetter input) => defenseInput = input;

    public void OnBeginDrag(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left)
            defenseInput?.BeginDefenseDrag(this, e);
    }

    public void OnDrag(PointerEventData e) => defenseInput?.MoveDefenseDrag(this, e);

    public void OnEndDrag(PointerEventData e) => defenseInput?.EndDefenseDrag(this, e);

    public void SetRaisedRenderOrder(bool raised)
    {
        if (raised && raisedCanvas == null)
        {
            raisedCanvas = gameObject.AddComponent<Canvas>();
            raisedRaycaster = gameObject.AddComponent<GraphicRaycaster>();
        }
        if (raisedCanvas == null) return;

        Canvas root = raisedCanvas.rootCanvas;
        raisedCanvas.overrideSorting = raised;
        raisedCanvas.sortingLayerID = root.sortingLayerID;
        raisedCanvas.sortingOrder = raised ? root.sortingOrder + 1 : root.sortingOrder;
        raisedRaycaster.enabled = !raised;
    }

    public void SetDefenseDragRaycasts(bool dragging)
    {
        if (dragging)
        {
            defenseDragRaycasts = GetComponent<CanvasGroup>();
            if (defenseDragRaycasts == null)
                defenseDragRaycasts = gameObject.AddComponent<CanvasGroup>();
            defenseDragPreviousRaycasts = defenseDragRaycasts.blocksRaycasts;
            defenseDragRaycasts.blocksRaycasts = false;
        }
        else if (defenseDragRaycasts != null)
        {
            defenseDragRaycasts.blocksRaycasts = defenseDragPreviousRaycasts;
        }
    }

    public void MoveOnField(Vector3 position, Vector2 size)
    {
        if (hasFieldPose && fieldTargetPosition == position && fieldTargetSize == size &&
            (transform.position == position || DOTween.IsTweening(transform))) return;

        hasFieldPose = true;
        fieldTargetPosition = position;
        fieldTargetSize = size;
        transform.DOKill();
        transform.DOMove(position, 0.22f);
        transform.DOLocalRotate(Vector3.zero, 0.22f);

        var frame = FaceFrame;
        Vector2 frameSize = frame.rect.size;
        for (Transform child = frame; child != transform; child = child.parent)
            frameSize = Vector2.Scale(frameSize, new Vector2(Mathf.Abs(child.localScale.x), Mathf.Abs(child.localScale.y)));

        transform.DOScale(new Vector3(size.x / frameSize.x, size.y / frameSize.y, 1), 0.22f);
    }

    public void SetDefensePresentation(bool focused, bool pending, float liftPixels, Camera camera)
    {
        SetDefenseOutline(focused || pending, pending);
        SetPendingHighlight(pending);

        var visual = (RectTransform)m_Card.transform;
        if (!pending)
        {
            if (defenseLiftActive) visual.anchoredPosition = defenseVisualOrigin;
            defenseLiftActive = false;
            return;
        }

        if (!defenseLiftActive) defenseVisualOrigin = visual.anchoredPosition;
        defenseLiftActive = true;
        defenseLiftPixels = liftPixels;
        defenseCamera = camera;
        UpdateDefenseVisualOffset();
    }

    private void LateUpdate()
    {
        if (defenseLiftActive) UpdateDefenseVisualOffset();
    }

    private void UpdateDefenseVisualOffset()
    {
        var visual = (RectTransform)m_Card.transform;
        Transform space = visual.parent;
        Vector3 origin = visual.position + space.TransformVector(defenseVisualOrigin - visual.anchoredPosition);
        Vector2 start = RectTransformUtility.WorldToScreenPoint(defenseCamera, origin);
        Vector2 unitUp = RectTransformUtility.WorldToScreenPoint(defenseCamera, origin + space.TransformVector(Vector3.up));
        float pixelsPerUnit = unitUp.y - start.y;
        if (Mathf.Abs(pixelsPerUnit) > 0.001f)
            visual.anchoredPosition = defenseVisualOrigin + Vector2.up * (defenseLiftPixels / pixelsPerUnit);
    }

    public void ReleaseFieldPose()
    {
        hasFieldPose = false;
        BindDefenseInput(null);
        SetDefensePresentation(false, false, 0f, null);
        transform.DOKill();
    }
    private void SetPendingHighlight(bool active)
    {
        if (active && pendingHighlight == null)
        {
            var layer = new GameObject("PendingHighlight", typeof(RectTransform));
            pendingHighlight = (RectTransform)layer.transform;
            pendingHighlight.SetParent(m_FrontSide.transform, false);
            RectTransform frame = FaceFrame;
            pendingHighlight.anchorMin = frame.anchorMin;
            pendingHighlight.anchorMax = frame.anchorMax;
            pendingHighlight.pivot = frame.pivot;
            pendingHighlight.anchoredPosition = frame.anchoredPosition;
            pendingHighlight.sizeDelta = frame.sizeDelta;

            pendingShade = CreateHighlightImage("Shade");
            pendingBorders[0] = CreateHighlightImage("Bottom");
            pendingBorders[1] = CreateHighlightImage("Top");
            pendingBorders[2] = CreateHighlightImage("Left");
            pendingBorders[3] = CreateHighlightImage("Right");
        }

        if (pendingHighlight == null) return;
        pendingHighlight.gameObject.SetActive(active);
        if (!active) return;

        pendingHighlight.SetAsLastSibling();
        pendingShade.color = new Color(0f, 0f, 0f, pendingShadeAlpha);
        float width = pendingBorderWidth;
        SetHighlightRect(pendingBorders[0], Vector2.zero, Vector2.right, new Vector2(-width, -width), new Vector2(width, 0f));
        SetHighlightRect(pendingBorders[1], Vector2.up, Vector2.one, new Vector2(-width, 0f), new Vector2(width, width));
        SetHighlightRect(pendingBorders[2], Vector2.zero, Vector2.up, new Vector2(-width, 0f), Vector2.zero);
        SetHighlightRect(pendingBorders[3], Vector2.right, Vector2.one, Vector2.zero, new Vector2(width, 0f));
    }

    private Image CreateHighlightImage(string name)
    {
        var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(pendingHighlight, false);
        image.color = new Color32(255, 167, 46, 255);
        image.raycastTarget = false;
        SetHighlightRect(image, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        return image;
    }

    private static void SetHighlightRect(Image image, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        RectTransform rect = image.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;
    }

    private void SetDefenseOutline(bool active, bool pending)
    {
        if (active && defenseOutline == null)
        {
            var frame = m_FrontSide.transform.GetChild(0).gameObject;
            defenseOutline = frame.AddComponent<Outline>();
            defenseOutline.effectColor = new Color32(255, 167, 46, 255);
            defenseOutline.useGraphicAlpha = false;
        }

        if (defenseOutline == null) return;
        defenseOutline.effectDistance = Vector2.one * (pending ? pendingBorderWidth + 4f : 5f);
        defenseOutline.enabled = active;
    }

    public void Init(CardInstance cardInstance)//카드 초기화 함수
    {
        selected = false;//프로퍼티에 초기화
        if (!IsPlayerHandCard || this.cardInstance != cardInstance)
            clickAble = true;



        if (cardInstance.isCardDataSOVaild() == true)
        {


            DisplayCost(cardInstance.GetCardCost());


            CardNameText.text = cardInstance.GetCardName();
            BottomDamageNumberText.text = cardInstance.GetAttack().ToString();
            BottomPowerNumbercardEffectText.text = cardInstance.GetPower().ToString();



            cardEffectText.text = "";
            illustration.sprite = cardInstance.GetIllustration();


            foreach (var effect in cardInstance.GetHitEffects())
            {
                if (effect.conditions.Length != 0)
                {
                    foreach (var condition in effect.conditions)
                    {
                        cardEffectText.text += condition.GetEvaluateScript() + "\n";//우선 조건이 있으면 조건을 적음
                    }

                }
                cardEffectText.text += effect.effects.GetCardScript(effect.effectPower) + "\n";//적중효과를 적음

            }

            if (cardInstance.GetCardType() is CardDataSO.CardType.Block)
            {

                cardEffectText.text += string.Format("{0}방어력", cardInstance.GetBlockPower()) + "\n";
            }
            switch (cardInstance.GetCardType())
            {
                case CardDataSO.CardType.Attack:
                    CardTypeText.text = "공격";
                    break;
                case CardDataSO.CardType.Block:
                    CardTypeText.text = "수비";
                    break;
                default:
                    CardTypeText.text = "타입없음";
                    break;
            }
        }
        else
        {
            Debug.Log("카드데이터가 안왔다");
        }
        if (cardInstance != null)
        {
            this.cardInstance = cardInstance;
        }
        else
        {
            Debug.Log("카드데이터가 안왔다");
        }
    }

    // 카드 코스트 아이콘을 출력하는 함수 추가 ================================== 26.07.03 이재우 업데이트
    public void DisplayCost(CardDataSO.Cost[] costs)
    {



        // 만약 이전에 코스트 아이콘이 이미 생성되어 있었다면 모두 지우기
        for (int i = cardCostParent.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = cardCostParent.transform.GetChild(i);
            Destroy(child.gameObject);
        }


        foreach (var currCost in costs)
        {
            switch (currCost.color)
            {
                case CardDataSO.ColorType.red:
                    for (int j = 0; j < currCost.cost; j++)
                    {
                        GameObject newCostObj = Instantiate(m_RedcostIcon);
                        newCostObj.transform.SetParent(cardCostParent.transform, false);
                    }
                    break;
                case CardDataSO.ColorType.green:
                    for (int j = 0; j < currCost.cost; j++)
                    {
                        GameObject newCostObj = Instantiate(m_GreencostIcon);
                        newCostObj.transform.SetParent(cardCostParent.transform, false);
                    }
                    break;

                case CardDataSO.ColorType.blue:
                    for (int j = 0; j < currCost.cost; j++)
                    {
                        GameObject newCostObj = Instantiate(m_BluecostIcon);
                        newCostObj.transform.SetParent(cardCostParent.transform, false);
                    }
                    break;

                case CardDataSO.ColorType.gray:
                    for (int j = 0; j < currCost.cost; j++)
                    {
                        GameObject newCostObj = Instantiate(m_GraycostIcon);
                        newCostObj.transform.SetParent(cardCostParent.transform, false);
                    }
                    break;

                case CardDataSO.ColorType.white:
                    for (int j = 0; j < currCost.cost; j++)
                    {
                        GameObject newCostObj = Instantiate(m_WhitecostIcon);
                        newCostObj.transform.SetParent(cardCostParent.transform, false);
                    }
                    break;
                case CardDataSO.ColorType.black:
                    for (int j = 0; j < currCost.cost; j++)
                    {
                        GameObject newCostObj = Instantiate(m_BlackcostIcon);
                        newCostObj.transform.SetParent(cardCostParent.transform, false);
                    }
                    break;
                case CardDataSO.ColorType.colorless:
                    for (int j = 0; j < currCost.cost; j++)
                    {
                        GameObject newCostObj = Instantiate(m_NoColorcostIcon);
                        newCostObj.transform.SetParent(cardCostParent.transform, false);
                    }
                    break;


            }







        }



    }
}