using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class CardInventorySort : MonoBehaviour
{
    public enum SortMode
    {
        Default,
        CostAscending,
        CostDescending,
        AttackAscending,
        AttackDescending,
        IdAscending
    }

    [Header("References")]
    [SerializeField] private CardInventoryUI inventoryUI;
    [SerializeField] private TMP_Dropdown sortDropdown;

    private void Awake()
    {
        SetupDropdown();
    }

    private void OnEnable()
    {
        if (inventoryUI != null)
        {
            inventoryUI.OnInventoryReloaded += ReapplyCurrentSort;
        }
    }

    private void OnDisable()
    {
        if (inventoryUI != null)
        {
            inventoryUI.OnInventoryReloaded -= ReapplyCurrentSort;
        }
    }

    private void SetupDropdown()
    {
        if (sortDropdown == null)
        {
            Debug.LogError("SortDropdown이 연결되지 않았습니다.");
            return;
        }

        sortDropdown.ClearOptions();

        List<string> options = new List<string>
        {
            "기본 순서",
            "코스트 낮은 순",
            "코스트 높은 순",
            "공격력 낮은 순",
            "공격력 높은 순",
            "번호순"
        };

        sortDropdown.AddOptions(options);
        sortDropdown.onValueChanged.AddListener(OnSortChanged);

        sortDropdown.SetValueWithoutNotify(0);
        sortDropdown.RefreshShownValue();
    }

    private void ReapplyCurrentSort()
    {
        if (sortDropdown == null)
            return;

        OnSortChanged(sortDropdown.value);
    }

    private void OnSortChanged(int index)
    {
        if (inventoryUI == null)
            return;

        SortMode mode = (SortMode)index;

        List<CardInstance> cards = inventoryUI.GetOriginalCards();
        List<CardInstance> sortedCards = SortCards(cards, mode);

        inventoryUI.ApplySortedCards(sortedCards);
    }

    private List<CardInstance> SortCards(List<CardInstance> cards, SortMode mode)
    {
        switch (mode)
        {
            case SortMode.CostAscending:
                return cards
                    .OrderBy(c => GetTotalCost(c))
                    .ThenBy(c => c.GetCardId())
                    .ToList();

            case SortMode.CostDescending:
                return cards
                    .OrderByDescending(c => GetTotalCost(c))
                    .ThenBy(c => c.GetCardId())
                    .ToList();

            case SortMode.AttackAscending:
                return cards
                    .OrderBy(c => GetSafeAttack(c))
                    .ThenBy(c => c.GetCardId())
                    .ToList();

            case SortMode.AttackDescending:
                return cards
                    .OrderByDescending(c => GetSafeAttack(c))
                    .ThenBy(c => c.GetCardId())
                    .ToList();

            case SortMode.IdAscending:
                return cards
                    .OrderBy(c => c.GetCardId())
                    .ToList();

            default:
                return cards;
        }
    }

    private int GetTotalCost(CardInstance card)
    {
        var costs = card.GetCardCost();
        if (costs == null || costs.Length == 0)
            return 0;

        return costs.Sum(c => c.cost);
    }

    private int GetSafeAttack(CardInstance card)
    {
        if (card.owner != null)
            return card.GetAttack();

        CardDataSO so = inventoryUI.GetCardDataSO(card.GetCardId());
        return so != null ? so.attack : 0;
    }

    private void OnDestroy()
    {
        if (sortDropdown != null)
            sortDropdown.onValueChanged.RemoveListener(OnSortChanged);
    }
}