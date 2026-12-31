using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "SO/Conditions/IsCardWhere")]
public class IsCardWhereLocationConditionSO : ConditionSO //카드가 어디 위치해있는지 조건
{
    [SerializeField] CommonClass.ZoneType where;//자신의 존에서만 한정


    public bool ChecksAttackZone =>   where is CommonClass.ZoneType.AttackZone;

    public override bool Evaluate(CardContext ctx)
    {
     
            switch (where)
            {
                case CommonClass.ZoneType.AttackZone:
                    {
                       if (ctx.gameLoopData.currAttackCard == ctx.usedCard) return true;break;
                    }
                case CommonClass.ZoneType.HandZone:
                    {
                        foreach (var item in ctx.usedEntity.HandCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                    }
                    break;
                case CommonClass.ZoneType.BlockZone:
                    {
                        foreach (var item in ctx.usedEntity.BlockCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                    }
                    break;
                case CommonClass.ZoneType.GraveZone:
                    {
                        foreach (var item in ctx.usedEntity.GraveCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                        break;
                    }

            }
       



        return false;
    }

    public override string GetEvaluateScript(CardContext ctx = null)
    {
        return "카드의 위치조건";
    }
}
