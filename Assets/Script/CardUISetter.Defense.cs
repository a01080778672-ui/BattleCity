using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public partial class CardUISetter
{
    private static readonly Vector2 SlotCardSize = new Vector2(100, 140);
    private static readonly Vector2 AttackCardSize = new Vector2(210, 294);
    private static readonly Vector2 DefenseRowOffset = new Vector2(0f, -134f);
    private static readonly Vector2 StackedAttackOffset = new Vector2(0f, 114f);
    private static readonly Vector2 DefenseDropOffset = new Vector2(0f, -118f);
    private const float DefenseSpacing = 116;

    [Header("Defense Input")]
    [SerializeField, Min(0f)] private float defenseSelectionLiftPixels = 20f;
    [SerializeField, Min(0f)] private float playerProfileLowerOffset = 8f;

    [SerializeField] private RectTransform playerCombatProfile;
    [SerializeField] private RectTransform enemyCombatProfile;
    [SerializeField] private RectTransform combatPhaseLabel;
    private Vector2 phaseLabelHome;
    private Vector2 playerProfileHome;
    private Vector2 enemyProfileHome;

    private CardView focusedDefenseCard;
    private float defenseClickTime;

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
        if (focusedDefenseCard == found) ClearDefenseFocus();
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
        if (enemyCount > 0)
            CollectSelectedCards(enemyBlockCards, fieldEnemy.SelectedDefenseCards);

        ArrangeDefenseSlots(playerBlockCards, playerBlockCardZones, isPlayer: true);
        ArrangeDefenseSlots(enemyBlockCards, enemyBlockCardZones, isPlayer: false);

        if (attackCard != null)
        {
            RectTransform attackAnchor = fieldPhase is PlayerTryBlockPhaseState ? EnemyAttackZone : PlayerAttackZone;
            Vector2 offset = visibleDefenseCards.Count > 0 ? StackedAttackOffset : Vector2.zero;
            attackCard.MoveOnField(attackAnchor.TransformPoint((Vector3)attackAnchor.rect.center + (Vector3)offset),
                AttackCardSize);
            attackCard.transform.SetAsLastSibling();
        }

        for (int i = 0; i < visibleDefenseCards.Count; i++)
        {
            CardView card = visibleDefenseCards[i];
            if (card == defenseDragCard) continue;
            float offset = (i - (visibleDefenseCards.Count - 1) / 2f) * DefenseSpacing;
            if (!card.isFront) card.isFront = true;
            Vector2 position = DefenseRowOffset + new Vector2(offset, 0f);
            card.MoveOnField(PlayerAttackZone.TransformPoint((Vector3)PlayerAttackZone.rect.center + (Vector3)position),
                SlotCardSize);
            card.transform.SetAsLastSibling();
        }

        ArrangeCombatProfiles(visibleDefenseCards.Count > 0);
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

    private void ArrangeDefenseSlots(List<CardView> cards, List<RectTransform> zones, bool isPlayer)
    {
        for (int i = 0; i < cards.Count; i++)
        {
            CardView card = cards[i];
            bool reserved = !isPlayer && card != null && visibleDefenseCards.Contains(card);
            var box = zones[i].GetComponent<Image>();
            if (box != null) box.color = reserved ? new Color(0.72f, 0.72f, 0.72f) : Color.white;

            if (card == null || reserved) continue;

            if (card != defenseDragCard)
            {
                card.isFront = isPlayer;
                card.MoveOnField(zones[i].position, SlotCardSize);
            }
            if (isPlayer)
            {
                bool pending = fieldPhase is PlayerTryBlockPhaseState && cardUseManager.CanEditDefense &&
                               cardUseManager.IsDefenseSelected(card.cardInstance);
                card.SetDefensePresentation(card == focusedDefenseCard, pending, defenseSelectionLiftPixels, HandCamera);
            }
        }
    }

    private void ArrangeCombatProfiles(bool stacked)
    {
        // The centered attack and defense row share the play area with both profiles.
        var offset = stacked ? new Vector2(424f, 0f) : Vector2.zero;
        if (playerCombatProfile != null)
            playerCombatProfile.anchoredPosition = playerProfileHome + offset - Vector2.up * playerProfileLowerOffset;
        if (enemyCombatProfile != null) enemyCombatProfile.anchoredPosition = enemyProfileHome + offset + Vector2.up * playerProfileLowerOffset;
        if (combatPhaseLabel != null) combatPhaseLabel.anchoredPosition = phaseLabelHome + offset;
    }

    private int GetPlayerSlotAt(Vector2 screenPoint, Camera camera)
    {
        return playerBlockCardZones.FindIndex(zone =>
            RectTransformUtility.RectangleContainsScreenPoint(zone, screenPoint, camera));
    }

    public void ClickDefenseCard(CardView card, float time)
    {
        if (!cardUseManager.CanEditDefense || !playerBlockCards.Contains(card) ||
            cardUseManager.IsDefenseSelected(card.cardInstance))
        {
            ClearDefenseFocus();
            return;
        }

        if (focusedDefenseCard != null && focusedDefenseCard.cardInstance == card.cardInstance &&
            time - defenseClickTime <= doubleClickInterval)
        {
            ClearDefenseFocus();
            cardUseManager.TrySelectDefense(card.cardInstance);
            return;
        }

        focusedDefenseCard = card;
        defenseClickTime = time;
        fieldLayoutDirty = true;
    }

    private void UpdateDefenseFocus(Vector2 pointer)
    {
        GameObject target = RaycastCardSurface(pointer);
        if (target == null || target.GetComponentInParent<CardView>() != focusedDefenseCard)
            ClearDefenseFocus();
    }

    private void ClearDefenseFocus()
    {
        if (focusedDefenseCard == null) return;
        focusedDefenseCard = null;
        fieldLayoutDirty = true;
    }

    private void OnDefenseSelectionChanged(EventBus.PlayerDefenseSelectionChanged e)
    {
        ClearDefenseFocus();
        fieldLayoutDirty = true;
    }

    public void BeginDefenseDrag(CardView card, PointerEventData e)
    {
        int slot = playerBlockCards.IndexOf(card);
        if (defenseDragCard != null || slot < 0) return;

        GameState phase = fsmManager.GetCurrState();
        if (!cardUseManager.CanCancelSet(card.cardInstance) && !cardUseManager.CanEditDefense) return;

        ClearDefenseFocus();
        defenseDragPhase = phase;
        defenseDragCard = card;
        defenseDragSlot = slot;
        card.transform.DOKill();
        card.HideHoverDetails();
        card.SetDefenseDragRaycasts(true);
        card.SetRaisedRenderOrder(true);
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
            if (targetSlot < 0 && e.position.y <= GetHandDropBoundary(viewport))
                cardUseManager.TryCancelSet(card.cardInstance);
        }
        else if (cardUseManager.IsDefenseSelected(card.cardInstance))
        {
            if (targetSlot == originalSlot)
                cardUseManager.TryCancelDefense(card.cardInstance);
        }
        else if (RectTransformUtility.ScreenPointToLocalPointInRectangle(PlayerAttackZone,
                     e.position, e.pressEventCamera, out Vector2 point))
        {
            Vector2 center = PlayerAttackZone.rect.center + DefenseDropOffset;
            var dropZone = new Rect(center - new Vector2(224f, 78f), new Vector2(448f, 156f));
            if (dropZone.Contains(point)) cardUseManager.TrySelectDefense(card.cardInstance);
        }
    }

    private void CancelDefenseDrag()
    {
        if (defenseDragCard == null) return;
        defenseDragCard.SetDefenseDragRaycasts(false);
        defenseDragCard.SetRaisedRenderOrder(false);
        defenseDragCard = null;
        defenseDragPhase = null;
        fieldLayoutDirty = true;
    }
}