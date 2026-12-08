using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "EnergyBlockPower",
    menuName = "SO/Effects/EnergyBlockPower"
)]
public class EnergyBlockPowerEffectSO : EffectSO
{
    [Header("Modifier 설정")]
    [SerializeField] private int buffIconID;
    [SerializeField] private string buffScript = "보유 에너지에 비례한 방어도";

    // EnergyGenerator 참조 캐싱
    [NonSerialized]
    private EnergyGenerator cachedEnergyGenerator;

    public override void Execute(CardContext ctx, int effectPower)
    {
        if (ctx == null || ctx.usedCard == null || ctx.usedEntity == null)
            return;

        // EnergyGenerator 검색 및 캐싱
        if (cachedEnergyGenerator == null)
        {
            cachedEnergyGenerator = FindFirstObjectByType<EnergyGenerator>();
        }

        if (cachedEnergyGenerator == null)
        {
            Debug.LogWarning("EnergyGenerator를 찾을 수 없습니다.");
            return;
        }

        // 카드 소유자의 실제 에너지 수량 확인
        int energyCount =
            cachedEnergyGenerator.GetEnergyCount(ctx.usedEntity.type);

        // 해당 카드에 이미 적용된 Modifier 검색
        Modifier existingBuff = null;

        foreach (var buff in ctx.usedCard.currBuff)
        {
            if (buff.stat == Modifier.StatType.BlockPower &&
                buff.iconID == buffIconID)
            {
                existingBuff = buff;
                break;
            }
        }

        // 기존 Modifier가 있다면 value만 변경
        if (existingBuff != null)
        {
            if (existingBuff.value == energyCount)
                return;

            existingBuff.value = energyCount;

            EventBus.Publish(
                new EventBus.CardBuffChanged
                {
                    card = ctx.usedCard
                }
            );
        }
        else
        {
            // 없다면 새 Modifier 추가
            Modifier newBuff = new Modifier(
                Modifier.StatType.BlockPower,
                energyCount,
                new List<ConditionSO>(),
                1,
                buffIconID,
                buffScript
            );

            ctx.usedCard.AddBuff(newBuff);
        }
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        return "현재 보유 에너지 수만큼 방어도가 증가한다.";
    }
}
