
using System;
using UnityEngine;
using static CardDataSO;

[CreateAssetMenu(
    fileName = "HealEnergyEffect",
    menuName = "SO/Effects/HealEnergyEffectSO"
)]
public class HealEnergyEffectSO : EffectSO
{
    [Serializable]
    public struct EnergyRecovery
    {
        public ColorType color;
        public int count;
    }

    [Header("회복할 에너지")]
    [SerializeField] private EnergyRecovery[] recoveries;

    public override void Execute(CardContext ctx, int effectPower)
    {
        EnergyGenerator energy = ctx?.gameLoopData?.Energy;
        if (ctx?.usedEntity == null || energy == null || recoveries == null) return;

        foreach (EnergyRecovery recovery in recoveries)
            energy.AddEnergy(ctx.usedEntity.type, recovery.color, recovery.count);
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        string description = "";

        foreach (EnergyRecovery recovery in recoveries)
        {
            if (recovery.count <= 0) continue;

            if (description != "") description += ", ";

            description +=
                $"{recovery.color} 에너지 {recovery.count}개";
        }

        return description + "를 회복한다.";
    }
}
