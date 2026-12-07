using DG.Tweening;
using TMPro;
using UnityEngine;

public class NormalMarket : MonoBehaviour
{
    [SerializeField] private CardDB cardDB;
    [SerializeField] private RectTransform[] cardSlots;
    [SerializeField] private TMP_Text[] priceLabels;
    [SerializeField] private GameObject[] soldOutMarkers;
    [SerializeField] private UnityEngine.UI.Button purchaseButton;
    [SerializeField] private TMP_Text purchaseMessageText;
    [SerializeField, Min(0f)] private float selectionLift = 14f;
    [SerializeField, Min(1f)] private float selectionSpeed = 100f;
    [SerializeField, Min(1)] private int minPrice = 2;
    [SerializeField, Min(1)] private int maxPrice = 5;
    [SerializeField] private GameObject CheckWindow;

    private sealed class Entry
    {
        internal readonly EventCardOffer Offer;
        internal readonly GameObject PriceRow;
        internal readonly GameObject SoldOutMarker;
        internal readonly Vector2 RestPosition;
        internal readonly int Price;

        internal Entry(EventCardOffer offer, TMP_Text priceLabel, GameObject soldOutMarker, int price)
        {
            Offer = offer;
            PriceRow = priceLabel.transform.parent.gameObject;
            SoldOutMarker = soldOutMarker;
            RestPosition = offer.Visual.anchoredPosition;
            Price = price;
            priceLabel.text = price.ToString();
            SoldOutMarker.SetActive(false);
        }
    }

    private Entry selected;

    private void Start()
    {
        if (purchaseButton != null)
            purchaseButton.interactable = false;

        if (purchaseButton == null || purchaseMessageText == null ||
            priceLabels == null || priceLabels.Length != 3 ||
            soldOutMarkers == null || soldOutMarkers.Length != 3)
        {
            Debug.LogError("Assign the purchase button, purchase message, three price labels, and three sold-out markers.", this);
            return;
        }

        purchaseMessageText.gameObject.SetActive(false);
        for (int i = 0; i < priceLabels.Length; i++)
        {
            if (priceLabels[i] == null || soldOutMarkers[i] == null)
            {
                Debug.LogError("Each market slot must have a price label and a sold-out marker.", this);
                return;
            }
        }

        EventCardOffer[] offers = EventCardOffer.Create(cardDB, cardSlots, this, faceUp: true);
        if (offers == null)
            return;

        int minimum = Mathf.Max(1, minPrice);
        int maximum = Mathf.Max(minimum, maxPrice);
        for (int i = 0; i < offers.Length; i++)
        {
            int price = Random.Range(minimum - 1, maximum) + 1;
            var entry = new Entry(offers[i], priceLabels[i], soldOutMarkers[i], price);
            entry.Offer.Button.onClick.AddListener(() => Select(entry));
        }

        purchaseButton.onClick.AddListener(BuySelectedCard);
    }

    public void PassMarket()
    {
        EventSceneUI eventScene = GetComponentInParent<EventSceneUI>();
        if (eventScene != null)
            eventScene.PassEvent();
    }

    private void Select(Entry entry)
    {
        if (selected == entry || !entry.Offer.Button.interactable)
            return;

        if (selected != null)
            AnimateSelection(selected, false);

        selected = entry;
        AnimateSelection(entry, true);
        purchaseButton.interactable = true;
        purchaseMessageText.gameObject.SetActive(false);
    }

    private void AnimateSelection(Entry entry, bool isSelected)
    {
        entry.Offer.SetHighlighted(isSelected);
        RectTransform visual = entry.Offer.Visual;
        visual.DOKill();

        Vector2 destination = entry.RestPosition + Vector2.up * (isSelected ? selectionLift : 0f);
        float duration = Vector2.Distance(visual.anchoredPosition, destination) / Mathf.Max(1f, selectionSpeed);
        visual.DOAnchorPos(destination, duration).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(visual.gameObject);
    }

    private void BuySelectedCard()
    {
        RunManager run = RunManager.Instance;
        if (selected == null || run == null)
            return;

        if (run.PlayerGold < selected.Price)
        {
            purchaseMessageText.gameObject.SetActive(true);
            return;
        }

        Entry purchased = selected;
        selected = null;
        purchaseButton.interactable = false;
        purchased.Offer.Button.interactable = false;
        run.AddCardAtPlayerDeck(purchased.Offer.Card.cardId, 1);
        run.ChangeGold(-purchased.Price);

        purchased.Offer.Visual.DOKill();
        purchased.Offer.Visual.gameObject.SetActive(false);
        purchased.PriceRow.SetActive(false);
        purchased.SoldOutMarker.SetActive(true);
        purchaseMessageText.gameObject.SetActive(false);
    }

    public void OpenCheckWindow()
    {
        CheckWindow.SetActive(true);
    }

    public void CloseCheckWindow()
    {
        CheckWindow.SetActive(false);
    }
}
