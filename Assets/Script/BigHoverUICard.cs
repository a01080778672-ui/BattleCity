using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class BigHoverUICard : MonoBehaviour
{

    //호버시 보일 큰 카드
    private CardView currShowCard;

    [SerializeField] GameObject BigHoverUiCard;
    [SerializeField] TextMeshProUGUI CardNameText;
    [SerializeField] TextMeshProUGUI CardTypeText;
    [SerializeField] TextMeshProUGUI CardEffectText;
    [SerializeField] TextMeshProUGUI CardBottomAttackNumberText;
    [SerializeField] TextMeshProUGUI CardBottomPowerNumberText;
    [SerializeField] GameObject m_RedcostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_BluecostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_BlackcostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_GraycostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_GreencostIcon;
    [SerializeField] GameObject m_WhitecostIcon;     // 카드 코스트 아이콘
    [SerializeField] GameObject m_NoColorcostIcon;
    [SerializeField] Image illustration;
    [SerializeField] private Transform previewCostParent;

    [SerializeField]CardDB cardDB;
    //호버시 보일 큰 카드





    public void ChangeCard(CardView card)
    {
        if (card == null || card.isFront == false) return;

        BigHoverUiCard.gameObject.SetActive(true);
        currShowCard=card;



        CardDataSO cardso = cardDB.GetCardSO(card.cardInstance.GetCardId());

        if (card.cardInstance.isCardDataSOVaild() == true)
        {



            DisplayPreviewCost(card.cardInstance.GetCardCost());
               
          
            CardNameText.text = card.cardInstance.GetCardName();
             CardBottomAttackNumberText.text = card.cardInstance.GetAttack().ToString();
            CardBottomPowerNumberText.text = card.cardInstance.GetPower().ToString();


              CardEffectText.text = "";
              illustration.sprite = card.cardInstance.GetIllustration();

            foreach (var effect in card.cardInstance.GetHitEffects())
            {
                if (effect.conditions.Length != 0)
                {
                     foreach (var condition in effect.conditions)
                    CardEffectText.text += condition.GetEvaluateScript() + "\n";//조건이 있으면 먼저 적음
                }


                 CardEffectText.text += effect.effects.GetCardScript(effect.effectPower) + "\n";//그 카드의 적중효과를 적음


            }
            if (card.cardInstance.GetCardType() == CardDataSO.CardType.Block)
            {
                CardEffectText.text += string.Format("{0}방어력", card.cardInstance.GetBlockPower()) + "\n";
            }
            switch (card.cardInstance.GetCardType())
            {
                case CardDataSO.CardType.Attack:
                     CardTypeText.text = "공격";
                    break;
                case CardDataSO.CardType.Block:
                  CardTypeText.text = "수비";
                    break;
                default:
                   CardTypeText.text = "타입없음";
                    break;
            }
        }
        else
        {
            Debug.Log("카드데이터가 안왔다");
        }
    }

    private void DisplayPreviewCost(CardDataSO.Cost[] costs)
    {
        if (previewCostParent == null)
        {
            GridLayoutGroup costLayout = BigHoverUiCard.GetComponentInChildren<GridLayoutGroup>(true);
            if (costLayout == null) return;

            previewCostParent = costLayout.transform;
        }

        for (int i = previewCostParent.childCount - 1; i >= 0; i--)
        {
            GameObject oldIcon = previewCostParent.GetChild(i).gameObject;
            oldIcon.SetActive(false);
            Destroy(oldIcon);
        }

        if (costs == null) return;

        foreach (CardDataSO.Cost cost in costs)
        {
            GameObject iconPrefab = cost.color switch
            {
                CardDataSO.ColorType.red => m_RedcostIcon,
                CardDataSO.ColorType.green => m_GreencostIcon,
                CardDataSO.ColorType.gray => m_GraycostIcon,
                CardDataSO.ColorType.blue => m_BluecostIcon,
                CardDataSO.ColorType.white => m_WhitecostIcon,
                CardDataSO.ColorType.black => m_BlackcostIcon,
                CardDataSO.ColorType.colorless => m_NoColorcostIcon,
                _ => null
            };

            if (iconPrefab == null) continue;

            for (int i = 0; i < cost.cost; i++)
            {
                Instantiate(iconPrefab, previewCostParent, false);
            }
        }
    }

    public void HideCard()
    {
        BigHoverUiCard.gameObject.SetActive(false);
    }
}
