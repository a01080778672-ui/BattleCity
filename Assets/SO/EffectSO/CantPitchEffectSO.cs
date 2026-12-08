using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "HealEnergyEffect",
    menuName = "SO/Effects/CantPitchEffectSO"
)]
public class CantPitchEffectSO : EffectSO
{
    public override void Execute(CardContext ctx, int effectPower)
    {
       //적중효과 발동 없..
    }

    public override string GetCardScript(int effectPower, CardContext ctx = null)
    {
        return "피치불가";
    }
}
