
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
        if (ctx == null || ctx.usedEntity == null)
            return;

        EnergyGenerator generator = FindObjectOfType<EnergyGenerator>();

        if (generator == null) return;

        bool isPlayer =
            ctx.usedEntity == ctx.gameLoopData.player;

        foreach (EnergyRecovery recovery in recoveries)
        {
            for (int i = 0; i < recovery.count; i++)
            {
                if (isPlayer)
                {
                    if (generator.IsFull()) return;

                    generator.AddPlayerEnergy(recovery.color);
                }
                else
                {
                    generator.AddEnemyEnergy(recovery.color);
                }
            }
        }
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
