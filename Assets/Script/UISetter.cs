using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public partial class UISetter : MonoBehaviour//카드만 만지는 CardUISetter와 다르게 얘는 다른 UI를 업데이트 해줍니다.
{
    [SerializeField] Canvas canvas;

    [SerializeField] GameObject deckViewer;//덱 창

    [SerializeField] GameObject graveViewer;//무덤 창

    [SerializeField] private RectTransform battleButtons;
    [SerializeField] private TMP_Text deckViewerTitle;
    [SerializeField] private TMP_Text graveViewerTitle;

    [SerializeField] GameObject logViewer;//로그창
    [SerializeField] RectTransform logButton;
    [SerializeField] TextMeshProUGUI logText;//로그 텍스트(임시)


    [SerializeField] TextMeshProUGUI[] alarmText;//여러개의 알람이 필요할때를 대비하여 배열로 받음
    [SerializeField] RectTransform alarmPos;
    [SerializeField] TextMeshProUGUI FSMuiText;


    [SerializeField] float gap=1.0f;
    [SerializeField] float alarmFadeTime = 1.0f;
    [SerializeField] float alarmInitTime = 2.0f;

    [SerializeField]BigHoverUICard HoverUICard;

    [SerializeField] private Image enemyAvatar;

    [SerializeField] private GameObject tutorialUI;
    [SerializeField] private Transform tutorialUIParent;

    [SerializeField] private Image fieldDimOverlay;




    private void OnEnable()
    {
        RunManager runManager = RunManager.Instance;

        if (runManager != null && tutorialUI != null && !runManager.IsPlayerSawTutorial)
        {
            Instantiate(tutorialUI, tutorialUIParent, false);
            runManager.PlayerSawTutorial();
        }

        enemyAvatar.sprite = runManager.GetCurrentEnemy().avatarImageInBattle;

        Canvas.preWillRenderCanvases += FitBattleControlsToCanvas;
        EventBus.Subscribe<EventBus.AlarmText>(e_Alarm);
        EventBus.Subscribe<EventBus.FSMChanged>(e_FSMTextChange);
        EventBus.Subscribe<EventBus.CardMouseIn>(e_CardMouseIn);
        EventBus.Subscribe<EventBus.CardMouseOut>(e_cardMouseOut);
    }

    private void OnDisable()
    {
        Canvas.preWillRenderCanvases -= FitBattleControlsToCanvas;
        EventBus.Unsubscribe<EventBus.AlarmText>(e_Alarm);
        EventBus.Unsubscribe<EventBus.FSMChanged>(e_FSMTextChange);
        EventBus.Unsubscribe<EventBus.CardMouseIn>(e_CardMouseIn);
        EventBus.Unsubscribe<EventBus.CardMouseOut>(e_cardMouseOut);

    }

    private void UpdateFieldDim(EventBus.FSMChanged e)
    {
        if (fieldDimOverlay == null) return;

        bool isDimmed =
            e.curr is PlayerSettingBlockPhaseState ||
            e.curr is PlayerTryBlockPhaseState ||
            e.curr is EnemySettingBlockPhaseState ||
            e.curr is EnemyTryBlockPhaseState;

        fieldDimOverlay.color = new Color(0f, 0f, 0f, isDimmed ? 0.7f : 0f);
    }
  
    void e_CardMouseIn(EventBus.CardMouseIn e)//어떤 카드에 마우스가 들어오면
    {
        if (e.card == null||e.card.isFront==false) return;
        HoverUICard.ChangeCard(e.card);
    }
    void e_cardMouseOut(EventBus.CardMouseOut e)
    {
        HoverUICard.HideCard();
    }

    void e_FSMTextChange(EventBus.FSMChanged e)
    {
        UpdateFieldDim(e);
        if (FSMuiText == null) return;
        switch (e.curr)
        {
            case PlayerMainPhaseState:
                FSMuiText.text = "플레이어 메인 페이즈";
                break;
            case PlayerSettingBlockPhaseState:
                FSMuiText.text = "플레이어 방어세팅 페이즈";
                break;
            case PlayerTryBlockPhaseState:
                FSMuiText.text = "플레이어 방어시도 페이즈";
                break;
            case EnemyMainPhaseState:
                FSMuiText.text = "적의 메인 페이즈";
                break;
            case EnemySettingBlockPhaseState:
                FSMuiText.text = "적의 방어세팅 페이즈";
                break;
            case EnemyTryBlockPhaseState:
                FSMuiText.text = "적의 방어시도 페이즈";
                break;
            case StartSettingState:
                FSMuiText.text = "게임시작 페이즈";
                break;


        }

    }


    void e_Alarm(EventBus.AlarmText e)
    {
        SetAlarm(e.alarmText);
    }
    void SetAlarm(string text)
    {
      
        foreach (var item in alarmText)//알람 텍스트들 중에서 반복문을 돌림
        {
            if (!item.gameObject.activeSelf)//그 텍스트 중에서 살아있지 않은 놈이라면
            {
                item.gameObject.SetActive(true);//다시 활성화 시킴
                item.text = text;//텍스트도 초기화
                item.rectTransform.position = alarmPos.position;//위치도 첫번째로
                PlayAlarmFade(item, alarmInitTime, alarmFadeTime);//두튜윈 재생 시작! 
             
                foreach (var item2 in alarmText)
                {
                    if(item2.gameObject.activeSelf==true&&item!=item2)
                    {
                        item2.rectTransform.position += new Vector3(0, gap, 0);
                    }
                }


                return;
            }
        }


        //여기 밑으로 갔다는 뜻은 쉬고있는 알림 텍스트가 없다는 뜻임.



        TextMeshProUGUI remindText = null;
        foreach(var item in alarmText)
        {
            if(remindText == null)
            {
                remindText = item;
                continue;
            }

            if(remindText.rectTransform.position.y<item.rectTransform.position.y)
            {
                remindText = item;
            }
        }
        remindText.text = text;//가장 위에 있던 놈을 가져와 텍스트 초기화
        remindText.rectTransform.position = alarmPos.position;//위치도 첫번째로
        PlayAlarmFade(remindText, alarmInitTime, alarmFadeTime);//두튜윈 재생 시작! 
        
        
        foreach (var item in alarmText)
        {
            if (item.gameObject.activeSelf == true && remindText != item)
            {
                item.rectTransform.position += new Vector3(0, gap, 0);
            }
        }

    }
    void PlayAlarmFade(TextMeshProUGUI text,float initTime,float fadeTime)//두튜윈을 이용해 만들어짐
    {
        DOTween.Kill(text);//이미 붙어있던 두튜윈을 제거해야함
        text.alpha = 1.0f;

        Sequence seq = DOTween.Sequence();
        seq.SetTarget(text);
        seq.SetLink(text.gameObject, LinkBehaviour.KillOnDestroy);
        
       
        seq.AppendInterval(initTime); // 5초 대기

        seq.Append(
            text.DOFade(0f, fadeTime) // 1초 동안 페이드 아웃
        );

        seq.OnComplete(() =>
        {
            text.gameObject.SetActive(false);//전부 실행 완료시 비활성화함
        });
    }

    public void OpenDeck(bool isEnemy = false)//덱 버튼에 줄 예정
    {
        if (deckViewerTitle != null) deckViewerTitle.text = isEnemy ? "적 덱" : "나의 덱";
        EventBus.Publish(new EventBus.DeckOpenButtonClicked { isEnemy = isEnemy });
        deckViewer.transform.localScale = Vector3.one;
    }
    public void CloseDeck()//덱 닫기 버튼에 줄 예정
    {
        deckViewer.transform.localScale = Vector3.zero;
    }
    public void OpenGrave(bool isEnemy = false)//무덤 버튼에 줄 예정
    {
        if (graveViewerTitle != null) graveViewerTitle.text = isEnemy ? "적 무덤" : "나의 무덤";
        EventBus.Publish(new EventBus.GraveOpenButtonClicked { isEnemy = isEnemy });
        graveViewer.transform.localScale = Vector3.one;
    }
    public void CloseGrave()//무덤 닫기 버튼에 줄 예정
    {
        graveViewer.transform.localScale = Vector3.zero;
    }
    private void FitBattleControlsToCanvas()
    {
        if (canvas == null) return;
        var canvasRect = (RectTransform)canvas.rootCanvas.transform;
        if (battleButtons != null && battleButtons.sizeDelta != canvasRect.rect.size)
            battleButtons.sizeDelta = canvasRect.rect.size;

        if (logButton == null) return;

        var bar = (RectTransform)logButton.parent;
        var canvasRight = canvasRect.TransformPoint(new Vector3(canvasRect.rect.xMax, 0f));
        float visibleBarRight = Mathf.Min(bar.rect.xMax, bar.InverseTransformPoint(canvasRight).x);
        var position = logButton.anchoredPosition;
        float x = visibleBarRight - bar.rect.xMax - 8f;
        if (Mathf.Approximately(position.x, x)) return;

        position.x = x;
        logButton.anchoredPosition = position;
    }

    public void OpenLog()//로그 버튼에 줄 예정
    {
        EventBus.Publish<EventBus.LogOpenButtonClicked>(new EventBus.LogOpenButtonClicked());
        logViewer.transform.localScale = Vector3.one;
    }
    public void CloseLog()//로그 닫기 버튼에 줄 예정
    {
        logViewer.transform.localScale = Vector3.zero;
    }

    

}
