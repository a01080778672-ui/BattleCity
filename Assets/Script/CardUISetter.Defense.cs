using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class CardUISetter
{
    private static readonly Vector2 SlotCardSize = new Vector2(100, 140);
    private static readonly Vector2 AttackCardSize = new Vector2(210, 294);
    private static readonly Vector2 DefenseCenter = new Vector2(0, -90);
    private const float DefenseSpacing = 116;

    private readonly List<CardView> visibleDefenseCards = new List<CardView>(4);
    private readonly Dictionary<CardView, int> setHandOrder = new Dictionary<CardView, int>();
    private int requestedSetSlot = -1;
    private bool fieldLayoutDirty = true;
    private GameState fieldPhase;
    private EnemyAI fieldEnemy;
    private int lastEnemySelectionCount;
    private CardView defenseDragCard;
    private int defenseDragSlot;
    private GameState defenseDragPhase;

    private void RestoreHandPosition(CardView card)
    {
        if (setHandOrder.TryGetValue(card, out int original))
        {
            int index = playerHandCards.FindIndex(other => !setHandOrder.TryGetValue(other, out int order) || order > original);
            if (index >= 0)
            {
                playerHandCards.Insert(index, card);
                return;
            }
        }
        playerHandCards.Add(card);
    }

    private CardView RemoveFieldCard(List<CardView> slots, CardInstance card)
    {
        int slot = slots.FindIndex(view => view != null && view.cardInstance == card);
        if (slot < 0) return null;

        CardView found = slots[slot];
        slots[slot] = null;
        if (defenseDragCard == found) CancelDefenseDrag();
        found.ReleaseFieldPose();
        fieldLayoutDirty = true;
        return found;
    }

    private void PlaceFieldCard(List<CardView> slots, CardView card, int slot)
    {
        if (slot < 0) slot = slots.FindIndex(view => view == null);
        if (slot < 0 || slots[slot] != null) return;

        slots[slot] = card;
        fieldLayoutDirty = true;
    }

    private void UpdateFieldPresentation()
    {
        if (handCanvas == null) return;
        if (fieldEnemy == null) fieldEnemy = FindAnyObjectByType<EnemyAI>();
        int enemyCount = fieldPhase is EnemyTryBlockPhaseState ? fieldEnemy?.SelectedDefenseCards.Count ?? 0 : 0;
        if (!fieldLayoutDirty && enemyCount == lastEnemySelectionCount) return;

        fieldLayoutDirty = false;
        lastEnemySelectionCount = enemyCount;
        visibleDefenseCards.Clear();
        if (fieldPhase is PlayerTryBlockPhaseState)
            CollectSelectedCards(playerBlockCards, cardUseManager.SelectedDefenseCards);
        else if (enemyCount > 0)
            CollectSelectedCards(enemyBlockCards, fieldEnemy.SelectedDefenseCards);

        ArrangeDefenseSlots(playerBlockCards, playerBlockCardZones);
        ArrangeDefenseSlots(enemyBlockCards, enemyBlockCardZones);

        if (attackCard != null)
        {
            Vector3 attackPosition = visibleDefenseCards.Count == 0
                ? PlayerAttackZone.position
                : FieldWorldPoint(new Vector2(0, 145));
            attackCard.MoveOnField(attackPosition, AttackCardSize, false);
            attackCard.transform.SetAsLastSibling();
        }

        for (int i = 0; i < visibleDefenseCards.Count; i++)
        {
            CardView card = visibleDefenseCards[i];
            if (card == defenseDragCard) continue;
            float offset = (i - (visibleDefenseCards.Count - 1) / 2f) * DefenseSpacing;
            if (!card.isFront) card.isFront = true;
            card.MoveOnField(FieldWorldPoint(DefenseCenter + new Vector2(offset, 0)), SlotCardSize, true);
            card.transform.SetAsLastSibling();
        }

        if (defenseDragCard != null) defenseDragCard.transform.SetAsLastSibling();
    }

    private void CollectSelectedCards(List<CardView> slots, IReadOnlyList<CardInstance> selected)
    {
        foreach (CardInstance card in selected)
        {
            CardView view = slots.Find(item => item != null && item.cardInstance == card);
            if (view != null) visibleDefenseCards.Add(view);
        }
    }

    private void ArrangeDefenseSlots(List<CardView> cards, List<RectTransform> zones)
    {
        for (int i = 0; i < cards.Count; i++)
        {
            CardView card = cards[i];
            bool reserved = card != null && visibleDefenseCards.Contains(card);
            var box = zones[i].GetComponent<Image>();
            if (box != null)
                box.color = reserved ? new Color32(101, 103, 109, 255) : new Color32(66, 68, 73, 255);

            if (card != null && !reserved && card != defenseDragCard)
            {
                card.isFront = cards == playerBlockCards;
                card.MoveOnField(zones[i].position, SlotCardSize, false);
            }
        }
    }

    private Vector3 FieldWorldPoint(Vector2 canvasPosition)
    {
        return handCanvas.transform.TransformPoint(canvasPosition);
    }

    private int GetPlayerSlotAt(Vector2 screenPoint, Camera camera)
    {
        return playerBlockCardZones.FindIndex(zone =>
            RectTransformUtility.RectangleContainsScreenPoint(zone, screenPoint, camera));
    }

    public void BeginDefenseDrag(CardView card, PointerEventData e)
    {
        int slot = playerBlockCards.IndexOf(card);
        if (defenseDragCard != null || slot < 0) return;

        GameState phase = fsmManager.GetCurrState();
        if (!cardUseManager.CanCancelSet(card.cardInstance) && !cardUseManager.CanEditDefense) return;

        defenseDragPhase = phase;
        defenseDragCard = card;
        defenseDragSlot = slot;
        card.transform.DOKill();
        card.HideHoverDetails();
        card.SetDefenseDragRaycasts(true);
        card.transform.SetAsLastSibling();
        MoveDefenseDrag(card, e);
    }

    public void MoveDefenseDrag(CardView card, PointerEventData e)
    {
        if (defenseDragCard != card) return;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(handSpace, e.position, e.pressEventCamera, out Vector3 world))
            card.transform.position = world;
    }

    public void EndDefenseDrag(CardView card, PointerEventData e)
    {
        if (defenseDragCard != card) return;
        GameState startedIn = defenseDragPhase;
        int originalSlot = defenseDragSlot;
        CancelDefenseDrag();

        if (startedIn != fsmManager.GetCurrState() || !handCanvas.pixelRect.Contains(e.position)) return;
        int targetSlot = GetPlayerSlotAt(e.position, e.pressEventCamera);
        if (cardUseManager.CanCancelSet(card.cardInstance))
        {
            Rect viewport = handCanvas.pixelRect;
            if (targetSlot < 0 && e.position.y <= viewport.yMin + viewport.height * handBoundaryViewportY)
                cardUseManager.TryCancelSet(card.cardInstance);
        }
        else if (visibleDefenseCards.Contains(card))
        {
            if (targetSlot == originalSlot)
                cardUseManager.TryCancelDefense(card.cardInstance);
        }
        else if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)handCanvas.transform,
                     e.position, e.pressEventCamera, out Vector2 point))
        {
            var dropZone = new Rect(DefenseCenter - new Vector2(224, 78), new Vector2(448, 156));
            if (dropZone.Contains(point)) cardUseManager.TrySelectDefense(card.cardInstance);
        }
    }

    private void CancelDefenseDrag()
    {
        if (defenseDragCard == null) return;
        defenseDragCard.SetDefenseDragRaycasts(false);
        defenseDragCard = null;
        defenseDragPhase = null;
        fieldLayoutDirty = true;
    }
}