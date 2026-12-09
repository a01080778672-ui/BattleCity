using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "SO/Conditions/IsCardWhere")]
public class IsCardWhereLocationConditionSO : ConditionSO //카드가 어디 위치해있는지 조건
{
    [SerializeField] CommonClass.ZoneType where;


    public bool ChecksAttackZone =>
        where is CommonClass.ZoneType.PlayerAttackZone or CommonClass.ZoneType.EnemyAttackZone;

    public override bool Evaluate(CardContext ctx)
    {
        if (ctx.usedEntity.type == IModifierOwner.UserType.player)
        {
            switch (where)
            {
                case CommonClass.ZoneType.PlayerAttackZone:
                    {
                       if (ctx.gameLoopData.currAttackCard == ctx.usedCard) return true;break;
                    }
                case CommonClass.ZoneType.PlayerHandZone:
                    {
                        foreach (var item in ctx.usedEntity.HandCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                    }
                    break;
                case CommonClass.ZoneType.PlayerBlockZone:
                    {
                        foreach (var item in ctx.usedEntity.BlockCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                    }
                    break;
                case CommonClass.ZoneType.PlayerGraveZone:
                    {
                        foreach (var item in ctx.usedEntity.GraveCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                        break;
                    }

            }
        }
        if (ctx.usedEntity.type == IModifierOwner.UserType.enemy)
        {
            switch (where)
            {
                case CommonClass.ZoneType.EnemyAttackZone:
                    {
                        if (ctx.gameLoopData.currAttackCard == ctx.usedCard) return true; break;
                    }
                case CommonClass.ZoneType.EnemyHandZone:
                    {
                        foreach (var item in ctx.usedEntity.HandCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                    }
                    break;
                case CommonClass.ZoneType.EnemyBlockZone:
                    {
                        foreach (var item in ctx.usedEntity.BlockCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                    }
                    break;
                case CommonClass.ZoneType.EnemyGraveZone:
                    {
                        foreach (var item in ctx.usedEntity.GraveCards)
                        {
                            if (item == ctx.usedCard) return true;
                        }
                        break;
                    }

            }
        }



        return false;
    }

    public override string GetEvaluateScript(CardContext ctx = null)
    {
        return "카드의 위치조건";
    }
}
