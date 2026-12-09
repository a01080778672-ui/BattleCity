
using UnityEngine;

[CreateAssetMenu(menuName = "SO/Effects/R009ChangeEnemyEnergy")]
public class ChangEnemyEnergy : EffectSO
{
    public override void Execute(CardContext ctx, int effectPower)
    {
        EnergyGenerator energy = ctx?.gameLoopData?.Energy;
        if (ctx?.targetEntity == null || energy == null) return;

        energy.ConvertToColorless(ctx.targetEntity.type);
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        return "상대의 모든 에너지를 무색으로 변경한다.";
    }
}
