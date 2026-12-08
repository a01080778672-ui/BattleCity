using DG.Tweening;
using UnityEngine;

public class CardSelectEvent : MonoBehaviour
{
    private const int TestCardId = 10;

    [SerializeField] private CardDB cardDB;
    [SerializeField] private RectTransform[] cardSlots;
    [SerializeField] private UnityEngine.UI.Button continueButton;
    [SerializeField, Min(1f)] private float flipSpeed = 360f;

    private EventCardOffer[] offers;
    private bool hasChosenCard;

    private void Start()
    {
        if (continueButton != null)
            continueButton.interactable = false;

        offers = EventCardOffer.Create(cardDB, cardSlots, this, faceUp: false, requiredId: TestCardId);
        if (offers == null)
            return;

        foreach (EventCardOffer offer in offers)
            offer.Button.onClick.AddListener(() => ChooseCard(offer));
    }

    private void ChooseCard(EventCardOffer offer)
    {
        RunManager run = RunManager.Instance;
        if (hasChosenCard || run == null)
            return;

        hasChosenCard = true;
        foreach (EventCardOffer candidate in offers)
            candidate.Button.interactable = false;

        run.AddCardAtPlayerDeck(offer.Card.cardId, 1);

        RectTransform visual = offer.Visual;
        float halfDuration = 90f / Mathf.Max(1f, flipSpeed);
        Vector3 originalRotation = visual.localEulerAngles;
        Vector3 sideways = originalRotation + new Vector3(0f, 90f, 0f);

        Sequence flip = DOTween.Sequence().SetUpdate(true).SetLink(visual.gameObject);
        flip.Append(visual.DOLocalRotate(sideways, halfDuration).SetEase(Ease.InQuad));
        flip.AppendCallback(() => offer.SetFaceUp(true));
        flip.Append(visual.DOLocalRotate(originalRotation, halfDuration).SetEase(Ease.OutQuad));

        if (continueButton != null)
            flip.OnComplete(() => continueButton.interactable = true);
    }

    public void ContinueEvent()
    {
        if (!hasChosenCard || continueButton == null || !continueButton.interactable)
            return;

        EventSceneUI eventScene = GetComponentInParent<EventSceneUI>();
        if (eventScene == null)
            return;

        continueButton.interactable = false;
        eventScene.PassEvent();
    }
}
