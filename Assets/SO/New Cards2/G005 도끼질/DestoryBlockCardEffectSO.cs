using UnityEngine;

[CreateAssetMenu(
    fileName = "DestroyBlockCardEffect",
    menuName = "SO/Effects/DestroyBlockCard"
)]
public class DestroyBlockCardEffectSO : EffectSO
{
    public override void Execute(CardContext ctx, int effectPower)
    {
        if (ctx == null || ctx.targetEntity == null)
            return;

        // 상대의 방어 세트 확인
        var blockCards = ctx.targetEntity.BlockCards;

        // 방어 세트가 3장 미만이면 효과 발동 안 함
        if (blockCards.Count < 3)
            return;

        // 무작위 방어 카드 선택
        int randomIndex = Random.Range(0, blockCards.Count);
        CardInstance selectedCard = blockCards[randomIndex];

        // 상대 무덤으로 이동
        EventBus.Publish(new EventBus.RequestRelocateCard
        {
            card = selectedCard,
            to = ctx.targetEntity.type == IModifierOwner.UserType.player
                ? (CommonClass.ZoneType.GraveZone )
                : (CommonClass.ZoneType.GraveZone),
            entityType= ctx.targetEntity.type == IModifierOwner.UserType.player
                ? (IModifierOwner.UserType.player)
                : (IModifierOwner.UserType.enemy)
        });
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        return "상대의 방어 세트가 3장 이상이라면 그중 무작위 카드 1장을 무덤으로 보낸다.";
    }
}
