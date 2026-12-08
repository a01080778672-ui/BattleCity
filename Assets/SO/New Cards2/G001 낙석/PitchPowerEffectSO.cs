using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(
    fileName = "PitchPower",
    menuName = "SO/Effects/PitchPower"
)]
public class PitchPowerEffectSO : EffectSO
{
    // 카드별로 이 효과가 적용한 Modifier를 저장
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

        // 이번 턴 피치 횟수가 0이면 이전 증가 효과 제거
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

        // 손패에서 사용된 뒤에는 기존 증가량을 유지
        if (!isInHand && !hasModifier)
            return;

        if (!isInHand)
            return;

        int newPower = pitchCount * effectPower;

        // 기존 Modifier 갱신
        if (hasModifier)
        {
            card.RemoveBuff(oldModifier);
        }

        Modifier newModifier = new Modifier(
            Modifier.StatType.Power,
            newPower,
            new List<ConditionSO>(),
            1,
            0,
            "피치한 카드 1장당 Power 증가"
        );

        card.AddBuff(newModifier);
        appliedModifiers[card] = newModifier;
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        return $"이번 턴에 카드를 피치할 때마다 Power가 {effectPower} 증가한다.";
    }
}
