
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(
    fileName = "PitchAttackEffectSO",
    menuName = "SO/Effects/PitchAttackEffect"
)]
public class PitchAttackEffectSO : EffectSO //이번턴에 차지한 횟수만큼 무슨 효과 줌
{
    // 카드별로 이 효과가 적용한 Modifier 저장
    private Dictionary<CardInstance, Modifier> appliedModifiers
        = new Dictionary<CardInstance, Modifier>();

    public override void Execute(CardContext ctx, int effectPower)
    {
        if (ctx == null || ctx.usedCard == null ||
            ctx.usedEntity == null || ctx.gameLoopData == null)
            return;

        CardInstance card = ctx.usedCard;

        // 이번 턴에 해당 플레이어가 피치한 횟수 계산
        int pitchCount = 0;

        foreach (var log in ctx.logs)
        {
            if (log.type == GameLoopData.LogType.TurnStart &&
                log.actor == ctx.usedEntity)
            {
                pitchCount = 0;
                continue;
            }

            if (log.type == GameLoopData.LogType.peach &&
                log.actor == ctx.usedEntity)
            {
                pitchCount++;
            }
        }

        bool hasModifier = appliedModifiers.TryGetValue(
            card, out Modifier oldModifier
        );

        // 피치 횟수가 0이면 기존 증가 효과 제거
        if (pitchCount <= 0)
        {
            if (hasModifier)
            {
                card.RemoveBuff(oldModifier);
                appliedModifiers.Remove(card);
            }

            return;
        }

        // 손패에 없는 카드는 새로 증가시키지 않음
        bool isInHand = ctx.usedEntity.HandCards.Contains(card);

        // 손패에서 사용된 뒤에는 기존 증가량 유지
        if (!isInHand)
            return;

        int newAttack = pitchCount * effectPower;

        // 기존 Modifier 갱신
        if (hasModifier)
        {
            oldModifier.value = newAttack;

            EventBus.Publish(
                new EventBus.CardBuffChanged { card = card }
            );

            return;
        }

        Modifier newModifier = new Modifier(
            Modifier.StatType.Attack,
            newAttack,
            new List<ConditionSO>(),
            1,
            0,
            "이번 턴 피치한 카드 수에 비례해 Attack 증가"
        );

        card.AddBuff(newModifier);
        appliedModifiers[card] = newModifier;
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        return $"이번 턴 피치한 카드 1장당 Attack이 {effectPower} 증가한다.";
    }
}
