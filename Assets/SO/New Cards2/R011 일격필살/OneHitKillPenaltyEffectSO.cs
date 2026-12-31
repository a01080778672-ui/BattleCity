using UnityEngine;

[CreateAssetMenu(menuName = "SO/Effects/R011OneHitKillPenalty")]
public class OneHitKillPenaltyEffectSO : EffectSO
{
    public override void Execute(CardContext ctx, int effectPower)
    {
        if (ctx?.usedEntity == null || ctx.gameLoopData == null ||
            ctx.usedEntity != ctx.gameLoopData.player)
            return;

        CardUseManager manager =
            Object.FindAnyObjectByType<CardUseManager>();

        if (manager == null)
        {
            Debug.LogError("CardUseManager를 찾을 수 없습니다.");
            return;
        }

        int currentBlockCount =
            ctx.gameLoopData.player.BlockCards.Count;

        OneHitKillPenaltyHandler handler =
            manager.GetComponent<OneHitKillPenaltyHandler>();

        if (handler == null)
        {
            handler = manager.gameObject
                .AddComponent<OneHitKillPenaltyHandler>();
        }

        handler.Apply(manager, currentBlockCount);

    }

    public override string GetCardScript(
        int effectPower, CardContext ctx = null)
    {
        return "이번 턴에 방어 카드를 추가로 세트할 수 없다.";
    }
}
