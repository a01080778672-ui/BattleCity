using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "SO/Conditions/Energy")]
public class EnergyConditionSO : ConditionSO
{
    [SerializeField] bool isUpper;
    [SerializeField] bool isUsersHp;
    [SerializeField] int number;


    public override bool Evaluate(CardContext ctx)
    {
        EntityInstance entity = isUsersHp ? ctx?.usedEntity : ctx?.targetEntity;
        EnergyGenerator energy = ctx?.gameLoopData?.Energy;
        if (entity == null || energy == null) return false;

        int balance = energy.GetEnergyCount(entity.type);
        return isUpper ? balance >= number : balance <= number;
    }

    public override string GetEvaluateScript(CardContext ctx = null)
    {
        string buffer = "";
        if (isUsersHp)
        {
            buffer += "사용자의에너지가";
        }
        else
        {
            buffer += "피격자의에너지가";
        }
        buffer += number.ToString();
        if (isUpper)
        {
            buffer += "이상이면,";
        }
        else
        {
            buffer += "이하이면,";
        }

        return buffer;
    }
}
