
using UnityEngine;
using static CardDataSO;

[CreateAssetMenu(menuName = "SO/Effects/R009ChangeEnemyEnergy")]
public class ChangEnemyEnergy : EffectSO
{
    public override void Execute(CardContext ctx, int effectPower)
    {
        if (ctx == null || ctx.usedEntity == null ||
            ctx.targetEntity == null || ctx.gameLoopData == null)
            return;

        EnergyGenerator generator =
            Object.FindObjectOfType<EnergyGenerator>();

        if (generator == null) return;

        // 상대가 플레이어인지 적인지 확인
        bool targetIsPlayer =
            ctx.targetEntity == ctx.gameLoopData.player;

        IModifierOwner.UserType targetType =
            targetIsPlayer ? IModifierOwner.UserType.player : IModifierOwner.UserType.enemy;

        int count = generator.GetEnergyCount(targetType);

        if (targetIsPlayer)
        {
            generator.RemoveAllPlayerEnergy();

            for (int i = 0; i < count; i++)
            {
                generator.AddPlayerEnergy(ColorType.colorless);
            }
        }
        else
        {
            generator.RemoveAllEnemyEnergy();

            for (int i = 0; i < count; i++)
            {
                generator.AddEnemyEnergy(ColorType.colorless);
            }
        }
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        return "상대의 모든 에너지를 무색으로 변경한다.";
    }
}
