
using UnityEngine;

[CreateAssetMenu(
    fileName = "RemoveHandCardEffect",
    menuName = "SO/Effects/RemoveHandCardEffect"
)]
public class RemoveHandCardEffectSO : EffectSO
{
    public override void Execute(CardContext ctx, int effectPower)
    {
        if (ctx == null || ctx.targetEntity == null ||
            ctx.gameLoopData == null)
            return;

        var handCards = ctx.targetEntity.HandCards;

        // 상대 손패가 비어 있다면 효과 종료
        if (handCards == null || handCards.Count == 0)
            return;

        // 무작위 손패 선택
        int randomIndex = Random.Range(0, handCards.Count);
        CardInstance selectedCard = handCards[randomIndex];

        // 대상이 플레이어인지 적인지에 따라 무덤 구역 결정
        CommonClass.ZoneType graveZone =
            ctx.targetEntity == ctx.gameLoopData.player
            ? CommonClass.ZoneType.PlayerGraveZone
            : CommonClass.ZoneType.EnemyGraveZone;

        // 선택한 카드를 무덤으로 이동
        EventBus.Publish(new EventBus.RequestRelocateCard
        {
            card = selectedCard,
            to = graveZone
        });
    }

    public override string GetCardScript(
        int effectPower,
        CardContext ctx = null)
    {
        return "공격 성공 시 상대의 손패에서 무작위 카드 1장을 무덤으로 보낸다.";
    }
}
