using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

internal sealed class EventCardOffer
{
    private const int OfferCount = 3;
    private readonly Transform front;
    private readonly Transform back;
    private UnityEngine.UI.Outline outline;

    internal CardDataSO Card { get; }
    internal RectTransform Visual { get; }
    internal UnityEngine.UI.Button Button { get; }

    private EventCardOffer(RectTransform slot, CardView view, CardDataSO card, bool faceUp)
    {
        Card = card;
        Visual = (RectTransform)view.transform;
        front = Visual.Find("보이는 카드를 묶어둔 빈 오브젝트/앞부분");
        back = front.parent.Find("뒷부분");
        view.enabled = false;

        Button = slot.GetComponent<UnityEngine.UI.Button>();
        if (Button == null)
            Button = slot.gameObject.AddComponent<UnityEngine.UI.Button>();

        Button.targetGraphic = slot.GetComponent<UnityEngine.UI.Image>();
        Button.transition = UnityEngine.UI.Selectable.Transition.None;

        front.Find("카드이름").GetComponent<TMP_Text>().text = card.cardName;
        front.Find("데미지 텍스트").GetComponent<TMP_Text>().text = card.attack.ToString();
        front.Find("파워 텍스트").GetComponent<TMP_Text>().text = card.power.ToString();
        front.Find("카드설명").GetComponent<TMP_Text>().text = Describe(card);
        front.Find("카드타입").GetComponent<TMP_Text>().text = card.type switch
        {
            CardDataSO.CardType.Attack => "공격",
            CardDataSO.CardType.Block => "수비",
            _ => "타입없음"
        };
        front.Find("일러스트").GetComponent<UnityEngine.UI.Image>().sprite = card.illustration;
        view.DisplayCost(card.cardCost ?? System.Array.Empty<CardDataSO.Cost>());
        SetFaceUp(faceUp);
    }

    internal static EventCardOffer[] Create(
        CardDB cardDB, RectTransform[] slots, MonoBehaviour owner, bool faceUp, int? requiredId = null)
    {
        if (cardDB == null || slots == null || slots.Length != OfferCount ||
            slots.Any(slot => slot == null) || slots.Distinct().Count() != OfferCount)
        {
            Debug.LogError("Assign a CardDB and three distinct card slots.", owner);
            return null;
        }

        CardView[] views = slots.Select(slot => slot.GetComponentInChildren<CardView>(true)).ToArray();
        if (views.Any(view => view == null))
        {
            Debug.LogError("Each card slot must contain a HandCard view.", owner);
            return null;
        }

        List<CardDataSO> pool = cardDB.GetAllCards().Where(card => card.cardId > 0).ToList();
        CardDataSO requiredCard = requiredId.HasValue ? cardDB.GetCardSO(requiredId.Value) : null;
        if (pool.Count < OfferCount || (requiredId.HasValue && !pool.Contains(requiredCard)))
        {
            Debug.LogError("CardDB must contain at least three playable cards and any required card.", owner);
            return null;
        }

        int requiredSlot = requiredId.HasValue ? Random.Range(0, OfferCount) : -1;
        if (requiredId.HasValue)
            pool.Remove(requiredCard);

        var offers = new EventCardOffer[OfferCount];
        for (int i = 0; i < offers.Length; i++)
        {
            CardDataSO card = requiredCard;
            if (i != requiredSlot)
            {
                int randomIndex = Random.Range(0, pool.Count);
                card = pool[randomIndex];
                pool.RemoveAt(randomIndex);
            }

            offers[i] = new EventCardOffer(slots[i], views[i], card, faceUp);
        }

        return offers;
    }

    internal void SetFaceUp(bool faceUp)
    {
        front.gameObject.SetActive(faceUp);
        back.gameObject.SetActive(!faceUp);
    }

    internal void SetHighlighted(bool highlighted)
    {
        if (outline == null)
        {
            outline = front.Find("카드 프레임").gameObject.AddComponent<UnityEngine.UI.Outline>();
            outline.effectColor = new Color(1f, 0.82f, 0.16f);
            outline.effectDistance = new Vector2(2.5f, 2.5f);
        }

        outline.enabled = highlighted;
    }

    private static string Describe(CardDataSO card)
    {
        if (!string.IsNullOrWhiteSpace(card.cardDescription))
            return card.cardDescription;

        var text = new StringBuilder();
        if (card.type == CardDataSO.CardType.Block)
            text.AppendLine($"{card.blockPower}방어력");

        if (card.hitEffects != null)
        {
            foreach (CardDataSO.EffectDefinition effect in card.hitEffects)
            {
                if (effect.effects == null)
                    continue;

                if (effect.conditions != null)
                {
                    foreach (var condition in effect.conditions)
                    {
                        if (condition != null)
                            text.AppendLine(condition.GetEvaluateScript());
                    }
                }

                text.AppendLine(effect.effects.GetCardScript(effect.effectPower));
            }
        }

        return text.ToString().TrimEnd();
    }
}
