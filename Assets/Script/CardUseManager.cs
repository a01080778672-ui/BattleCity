using System;
using System.Collections;
using System.Collections.Generic;

using System.Linq;
using UnityEngine;

public class CardUseManager : MonoBehaviour //카드의 사용 또는 피치를 당담하는 매니저이다.
{
    [SerializeField] CardDB cardDB;// start()에서 카드를 시작할때 아무거나 만들어주기 위해서 넣었음 지울수도 있음
    [SerializeField]FSMManager fsmManager;
    [SerializeField]GameLoopData _data;
    [SerializeField] int MaxPlayerCapacityBlockCardNumber = 4;
    [SerializeField] ModifierSystem modifierSystem;
    private readonly List<CardInstance> currSelectedBlockCards = new List<CardInstance>();
    private readonly HashSet<CardInstance> pendingSetCards = new HashSet<CardInstance>();
    private bool resolvingDefense;

    public bool CanUndoSets => fsmManager.GetCurrState() is PlayerMainPhaseState or PlayerSettingBlockPhaseState;
    public int PendingSetCount => pendingSetCards.Count;
    public IReadOnlyList<CardInstance> SelectedDefenseCards => currSelectedBlockCards;
    public bool CanEditDefense => !resolvingDefense && _data != null && _data.currAttackCard != null &&
                                  fsmManager.GetCurrState() is PlayerTryBlockPhaseState;

    [SerializeField] EnergyGenerator energyGenerator; //김종호 에너지 테스트용


    private void Start()
    {
        if (RunManager.Instance == null)
        {
            Debug.Log("RunManager가 없어 하드 코딩으로 플레이어 및 적의 덱 생성.");

            int j = 8;
            for (int i = 0; i < 4; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 1; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 1; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;

            for (int i = 0; i < 4; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;

            for (int i = 0; i < 2; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));//8
            }
            j++;
            for (int i = 0; i < 4; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.player, _data.player));
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));//9
            }

            for (int i = 0; i < 10; i++)
            {
                _data.AddPlayerDeckCard(new CardInstance(cardDB.GetCardSO(20), modifierSystem, IModifierOwner.UserType.player, _data.player));
             
            }

            // Enemy 덱 하드 코딩
            j = 1;
            for (int i = 0; i < 4; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 2; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 1; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 1; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;
            for (int i = 0; i < 4; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));
            }
            j++;

            for (int i = 0; i < 2; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));//8
            }
            j++;
            for (int i = 0; i < 12; i++)
            {
                _data.AddEnemyDeckCard(new CardInstance(cardDB.GetCardSO(j), modifierSystem, IModifierOwner.UserType.enemy, _data.enemy));//9
            }
            //Modifier bufferMod = new Modifier(Modifier.StatType.Power, 12, Modifier.ModifierTrigger.TurnStart, 1);
            // _data.player.AddBuff(bufferMod);
        }

        CreateDeck();
    }

    private void OnEnable()
    {
       
        EventBus.Subscribe<EventBus.CardRightClickedEvent>(e_CardRightClicked);
        EventBus.Subscribe<EventBus.BlockButtonClicked>(e_TryPlayerUseBlockCard);
        EventBus.Subscribe<EventBus.PlayerAttackSuccess>(e_PlayerSuccessAttack);
        EventBus.Subscribe<EventBus.EnemyAttackSuccess>(e_EnemySuccessAttack);


        EventBus.Subscribe<EventBus.FSMChanged>(e_FSMchanged);
        EventBus.Subscribe<EventBus.RelocateCardUI>(OnCardRelocated);

        EventBus.Subscribe<EventBus.NewCardAwaken>(e_AwakenCard);
    }

    private void OnDisable()
    {
    
        EventBus.Unsubscribe<EventBus.CardRightClickedEvent>(e_CardRightClicked);
        EventBus.Unsubscribe<EventBus.BlockButtonClicked>(e_TryPlayerUseBlockCard);
        EventBus.Unsubscribe<EventBus.PlayerAttackSuccess>(e_PlayerSuccessAttack);
        EventBus.Unsubscribe<EventBus.EnemyAttackSuccess>(e_EnemySuccessAttack);


        EventBus.Unsubscribe<EventBus.FSMChanged>(e_FSMchanged);
        EventBus.Unsubscribe<EventBus.RelocateCardUI>(OnCardRelocated);

        EventBus.Unsubscribe<EventBus.NewCardAwaken>(e_AwakenCard);
    }
    void e_AwakenCard(EventBus.NewCardAwaken e)
    {
        StartCoroutine(InitCardAwakeBuff(e));
    }
    IEnumerator InitCardAwakeBuff(EventBus.NewCardAwaken e)
    {
        yield return null;
        ApplyAwakeEffects(e.card, enteringAttackZone: false);
    }

    private void ApplyAwakeEffects(CardInstance card, bool enteringAttackZone)
    {
        if (card?.owner == null || _data == null || card.GetAwakeEffects() is not { } effects)
            return;

        EntityInstance target = enteringAttackZone ? _data.GetOtherEntity(card.owner) : null;
        CardContext context = new CardContext(card, fsmManager.GetCurrState(), _data, card.owner, target, _data.battleLogs);

        foreach (CardDataSO.EffectDefinition effect in effects)
        {
            if (effect.effects == null) continue;

            ConditionSO[] conditions = effect.conditions ?? Array.Empty<ConditionSO>();
            bool requiresAttackZone = conditions.Any(condition =>
                condition is IsCardWhereLocationConditionSO { ChecksAttackZone: true });

            if (requiresAttackZone == enteringAttackZone &&
                conditions.All(condition => condition != null && condition.Evaluate(context)))
            {
                effect.effects.Execute(context, effect.effectPower);
            }
        }
    }

    private void e_FSMchanged(EventBus.FSMChanged e)
    {
        if (e.curr is EnemyMainPhaseState or StartSettingState)
            pendingSetCards.Clear();

        currSelectedBlockCards.Clear();
        resolvingDefense = false;

        if (e.curr is PlayerMainPhaseState && (e.prev is StartSettingState or EnemyMainPhaseState))
        {
            if (!energyGenerator.IsFull()) energyGenerator.AddPlayerEnergy(CardDataSO.ColorType.red);
            if (!energyGenerator.IsFull()) energyGenerator.AddPlayerEnergy(CardDataSO.ColorType.red);
        }
        // 플레이어의 턴 종료 후 적 턴 시작 시 에너지 회복
        if (e.prev is PlayerSettingBlockPhaseState && e.curr is EnemyMainPhaseState)
        {
            //if (!energyGenerator.IsFullEnemy()) energyGenerator.AddEnemyEnergy(CardDataSO.ColorType.green);
            //if (!energyGenerator.IsFullEnemy()) energyGenerator.AddEnemyEnergy(CardDataSO.ColorType.green);
        }
    }

    private void OnCardRelocated(EventBus.RelocateCardUI e)
    {
        if (e.to is CommonClass.ZoneType.PlayerAttackZone or CommonClass.ZoneType.EnemyAttackZone)
            ApplyAwakeEffects(e.card, enteringAttackZone: true);

        if (e.from != CommonClass.ZoneType.PlayerBlockZone) return;
        pendingSetCards.Remove(e.card);
        if (!resolvingDefense && currSelectedBlockCards.Remove(e.card))
            EventBus.Publish(new EventBus.PlayerDefenseSelectionChanged());
    }

    public bool CanCancelSet(CardInstance card)
    {
        return CanUndoSets && pendingSetCards.Contains(card);
    }

    public bool TryCancelSet(CardInstance card)
    {
        if (!CanCancelSet(card)) return false;

        EventBus.Publish(new EventBus.RequestRelocateCard { card = card, to = CommonClass.ZoneType.PlayerHandZone });
        if (!IsInPlayerHand(card)) return false;

        return true;
    }

    public void CancelPendingSets()
    {
        if (!CanUndoSets) return;

        var cards = new List<CardInstance>(pendingSetCards);
        foreach (CardInstance card in cards)
            TryCancelSet(card);
    }

    public bool TrySelectDefense(CardInstance card)
    {
        if (!CanEditDefense || currSelectedBlockCards.Count >= MaxPlayerCapacityBlockCardNumber ||
            currSelectedBlockCards.Contains(card)) return false;

        foreach (CardInstance setCard in _data.player.BlockCards)
        {
            if (setCard != card) continue;
            currSelectedBlockCards.Add(card);
            EventBus.Publish(new EventBus.PlayerDefenseSelectionChanged());
            return true;
        }
        return false;
    }

    public bool IsDefenseSelected(CardInstance card) => currSelectedBlockCards.Contains(card);

    public void CancelDefenseSelection()
    {
        if (!CanEditDefense || currSelectedBlockCards.Count == 0) return;
        currSelectedBlockCards.Clear();
        EventBus.Publish(new EventBus.PlayerDefenseSelectionChanged());
    }

    public bool TryCancelDefense(CardInstance card)
    {
        if (!CanEditDefense || !currSelectedBlockCards.Remove(card)) return false;
        EventBus.Publish(new EventBus.PlayerDefenseSelectionChanged());
        return true;
    }
    public void SelectEnergyForHandCard(CardInstance card)
    {
        if (energyGenerator == null || card == null || energyGenerator.IsSelectedEnergy(card)) return;

        energyGenerator.ClearSelectedEnergy();
        energyGenerator.AutoSelectEnergy(card);
    }

    // Both hand gestures enter the existing attack or block setup rules here.
    public bool TryUsePlayerHandCard(CardInstance card)
    {
        if (card == null || _data == null || !IsInPlayerHand(card)) return false;

        GameState phase = fsmManager.GetCurrState();
        if (phase is not PlayerMainPhaseState && phase is not PlayerSettingBlockPhaseState)
        {
            EventBus.Publish(new EventBus.AlarmText { alarmText = "카드를 쓸수 있는 페이즈 아님" });
            return false;
        }

        if (phase is PlayerMainPhaseState && card.GetCardType() != CardDataSO.CardType.Block)
        {
            TryPlayerUseAttackCard(card);
            return !IsInPlayerHand(card);
        }

        if (_data.player.BlockCards.Count >= MaxPlayerCapacityBlockCardNumber) return false;

        var log = new GameLoopData.BattleLog
        {
            type = GameLoopData.LogType.SetBlock,
            card = card,
            cardId = card.GetCardId(),
            actor = _data.player,
            target = null
        };
        EventBus.Publish(new EventBus.RequestAddLog { newBattleLog = log });
        EventBus.Publish(new EventBus.RequestRelocateCard { card = card, to = CommonClass.ZoneType.PlayerBlockZone });
        if (IsInPlayerHand(card)) return false;

        pendingSetCards.Add(card);
        return true;
    }

    private bool IsInPlayerHand(CardInstance card)
    {
        foreach (var item in _data.player.HandCards)
        {
            if (item == card) return true;
        }
        return false;
    }

    void e_CardRightClicked(EventBus.CardRightClickedEvent e)
    {
        if (e.card == null) return;
       if(fsmManager.GetCurrState() is not PlayerMainPhaseState)
        {
            EventBus.Publish(new EventBus.AlarmText { alarmText = "피치할수 있는 페이즈아님" });
            return;
        }
       foreach (var item in _data.player.HandCards)//피치는 손패에서만 가능하므로 이렇게 검사
       {
            foreach(var buff in e.card.cardInstance.currBuff)
            {
                foreach (GetModifier.BuffEffects effect in buff.buffEffect)
                {
                    if (effect.buffeffect is CantPitchEffectSO)
                    {
                        EventBus.Publish(new EventBus.AlarmText { alarmText = "이 카드엔 피치불가 저주가 걸려 있습니다!" });

                        return;
                    }
                }
            }


            if (e.card.IsPlayerHandCard && e.card.selected && item == e.card.cardInstance)
            {
                //_data.player.currEnergy += 1; // 구버전 일단 지우지 않고 놔둠
                // 우클릭 = 카드 버리고 에너지 +1
                if(!energyGenerator.IsFull())
                    energyGenerator.AddPlayerEnergy(item.GetColorType());
                // 김종호 신규 카드에너지 추가부분



                GameLoopData.BattleLog bufferBattleLog = new GameLoopData.BattleLog();
                bufferBattleLog.type = GameLoopData.LogType.peach;
                bufferBattleLog.card = item;
                bufferBattleLog.cardId = item.GetCardId();
                bufferBattleLog.actor = _data.player;
                bufferBattleLog.target = null;
                //현재 턴수는 GameLoopData에서 이미 알고있어서 괜찮다.
                EventBus.Publish(new EventBus.RequestAddLog { newBattleLog = bufferBattleLog });//로그 추가하라고 이벤트 터트림.




                EventBus.Publish(new EventBus.RequestRelocateCard { card = e.card.cardInstance, to = CommonClass.ZoneType.PlayerGraveZone });//카드 스왑 매니저에 있는 카드 이동 시키기 이벤트 터트리기


             


                return;
            }
        }
        
    }



    private void e_TryPlayerUseBlockCard(EventBus.BlockButtonClicked e)
    {
        if (!CanEditDefense) return;

        int cost = GetDefenseCostPreview();
        if (_data.player.currEnergy < cost)
        {
            EventBus.Publish(new EventBus.AlarmText { alarmText = "코스트가 부족하여 카드를 쓸수 없다!" });
            return;
        }

        int blockScore =0;
        resolvingDefense = true;
        _data.player.currEnergy -= cost;

        foreach (CardInstance card in currSelectedBlockCards)
        {
            blockScore += DefenseResolutionBonus(card);
            if (card.GetCardType() is CardDataSO.CardType.Block)
                UseCard(new CardContext(card, fsmManager.GetCurrState(), _data, _data.player, _data.enemy));
        }

        foreach (CardInstance card in currSelectedBlockCards)
        {
            EventBus.Publish(new EventBus.RequestAddLog
            {
                newBattleLog = new GameLoopData.BattleLog
                {
                    type = GameLoopData.LogType.TryBlock, card = card, cardId = card.GetCardId(), actor = _data.player
                }
            });
            EventBus.Publish(new EventBus.RequestRelocateCard { card = card, to = CommonClass.ZoneType.PlayerGraveZone });
        }

        if (_data.currAttackCard.GetPower() <= blockScore)
        {
            EventBus.Publish(new EventBus.AlarmText { alarmText = "방어 성공" });
            EventBus.Publish(new EventBus.RequestAddLog
            {
                newBattleLog = new GameLoopData.BattleLog
                {
                    type = GameLoopData.LogType.AttackFail, card = _data.currAttackCard,
                    cardId = _data.currAttackCard.GetCardId(), actor = _data.enemy, target = _data.player
                }
            });
        }
        else
        {
            EventBus.Publish(new EventBus.AlarmText { alarmText = "방어 실패" });
            EventBus.Publish(new EventBus.EnemyAttackSuccess { player = _data.player, enemy = _data.enemy });
        }

        EventBus.Publish(new EventBus.RequestRelocateCard { card = _data.currAttackCard, to = CommonClass.ZoneType.EnemyGraveZone });
        EventBus.Publish(new EventBus.StartEnemyMainPhaseEvent());
    }

    private static int DefenseResolutionBonus(CardInstance card)
    {
        return card.GetCardType() is CardDataSO.CardType.Block ? card.GetBlockPower() : 1;
    }

    public int GetDefenseCostPreview()
    {
        int cost = 0;
        foreach (CardInstance card in currSelectedBlockCards)
        {
            if (card.GetCardType() is CardDataSO.CardType.Block && card.GetCardCost().Length > 0)
                cost += card.GetCardCost()[0].cost;
        }
        return cost;
    }

    private int GetBaseDefenseScore()
    {
        int score = 0;
        foreach (CardInstance card in currSelectedBlockCards)
            score += card.GetBlockPower();
        return score;
    }

    public int GetDefensePreview()
    {
        int score = 0;
        foreach (CardInstance card in currSelectedBlockCards)
            score += DefenseResolutionBonus(card);
        return score;
    }
    void e_EnemySuccessAttack(EventBus.EnemyAttackSuccess e)
    {
        CardContext context = new CardContext(_data.currAttackCard, fsmManager.GetCurrState(), _data, _data.enemy, _data.player);  

        UseCard(context);

    }
    void e_PlayerSuccessAttack(EventBus.PlayerAttackSuccess e)
    {
        CardContext context = new CardContext(_data.currAttackCard, fsmManager.GetCurrState(), _data, _data.player, _data.enemy);

        UseCard(context);

    }

    void TryPlayerUseAttackCard(CardInstance card)//공격 카드를 사용하는것을 판단
    {
        if (fsmManager?.GetCurrState() is not PlayerMainPhaseState)
        {
            EventBus.Publish(new EventBus.AlarmText { alarmText = "지금은 공격카드 쓸 턴이 아니다." });
            return;
        }

        // 기존 에너지 부족 확인 코드 |시작
        //int cost = card.GetCardCost()[0].cost;
  
        //if (_data.player.currEnergy < cost)
        //{
        //    EventBus.Publish(new EventBus.AlarmText
        //    {
        //        alarmText = "코스트가 부족하여 카드를 쓸수 없다!"
        //    });
        //    return;
        //}
        //_data.player.currEnergy -= card.GetCardCost()[0].cost;
        // 기존 에너지 부족 확인 코드 |끝
        // 신규 에너지 부족 확인 코드
        if (!energyGenerator.IsSelectedEnergy(card))
        {
            EventBus.Publish(new EventBus.AlarmText{alarmText = "선택한 에너지가 부족하거나 코스트가 맞지 않습니다!"});
            return;
        }
        energyGenerator.ConsumeSelectedEnergy();
        //여기 밑으로 가면 에너지는 충분


        GameLoopData.BattleLog bufferBattleLog = new GameLoopData.BattleLog();
        bufferBattleLog.type = GameLoopData.LogType.TryAttack;
        bufferBattleLog.card = card;
        bufferBattleLog.cardId = card.GetCardId();
        bufferBattleLog.actor = _data.player;
        bufferBattleLog.target = _data.enemy;
        //현재 턴수는 GameLoopData에서 이미 알고있어서 괜찮다.
        EventBus.Publish(new EventBus.RequestAddLog { newBattleLog = bufferBattleLog });//로그 추가하라고 이벤트 터트림.

        EventBus.Publish(new EventBus.RequestRelocateCard { card = card, to = CommonClass.ZoneType.PlayerAttackZone });
        //카드 스왑 매니저에 있는 카드 이동 시키기 이벤트 터트리기
        //카드를 써서 공격을 시도하는데 적이 방어여부를 고려하고 다시 플레이어 메인턴으로 가게될듯함.

        EventBus.Publish(new EventBus.StartEnemyTryBlockPhaseEvent { });//그러니까 이 이벤트가 필요하다.



    }


    void UseCard(CardContext useontext)
    {
        CardContext context = useontext;


        GameLoopData.BattleLog bufferBattleLog = new GameLoopData.BattleLog();
        bufferBattleLog.type = GameLoopData.LogType.AttackSuccess;
        bufferBattleLog.card = _data.currAttackCard;
        bufferBattleLog.cardId = _data.currAttackCard.GetCardId();
        bufferBattleLog.actor = useontext.usedEntity;
        bufferBattleLog.target = useontext.targetEntity;
        //현재 턴수는 GameLoopData에서 이미 알고있어서 괜찮다.
        EventBus.Publish(new EventBus.RequestAddLog { newBattleLog = bufferBattleLog });//로그 추가하라고 이벤트 터트림.





        int finalAttackPower= context.usedCard.GetAttack();

        



        if (context.usedCard == null) return;

        if (context.usedCard.GetCardType() is CardDataSO.CardType.Attack)
        {
            context.targetEntity.currHp -= finalAttackPower;
        }


        foreach (var effect in context.usedCard.GetHitEffects())
        {
            bool pass = true;
            foreach (var item in effect.conditions)
            {
                if (item.Evaluate(context) == false)
                { pass = false; break; }

            }
            if (pass)
            {

                effect.effects.Execute(context,effect.effectPower);//조건이 맞다면 그  효과를  수행합니다.
            }

        }
    }


    public int CheckCurrSelectedBlockCard()
    {
        return currSelectedBlockCards.Count;
    }
    public bool CheckBlockSuccess()
    {
        return CanEditDefense && _data.currAttackCard.GetPower() <= GetDefensePreview();
    }

    // RunManager에 저장된 플레이어 덱을 실제 덱으로 불러오는 함수.
    // 작성자: 이재우
    private void CreateDeck()
    {
        RunManager runManager = RunManager.Instance;

        if (runManager == null)
        {
            Debug.LogError("RunManager가 없습니다. 시작 씬에서 새 런을 시작하세요.", this);
            return;
        }

        foreach (PlayerCard entry in runManager.PlayerDeck)
        {
            CardDataSO cardData = cardDB.GetCardSO(entry.id);

            if (cardData == null)
            {
                Debug.LogError($"CardDB에 ID {entry.id} 카드가 없습니다.", this);
                continue;
            }

            for (int i = 0; i < entry.amount; i++)
            {
                var card = new CardInstance(cardData, modifierSystem, IModifierOwner.UserType.player, _data.player);

                _data.AddPlayerDeckCard(card);
            }
        }

        foreach (EnemyCard entry in runManager.EnemyDeck)
        {
            CardDataSO cardData = cardDB.GetCardSO(entry.id);

            if (cardData == null)
            {
                Debug.LogError($"CardDB에 ID {entry.id} 카드가 없습니다.", this);
                continue;
            }

            for (int i = 0; i < entry.amount; i++)
            {
                var card = new CardInstance(cardData, modifierSystem, IModifierOwner.UserType.enemy, _data.enemy);

                _data.AddEnemyDeckCard(card);
            }
        }
    }
}