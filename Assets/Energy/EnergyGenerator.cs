using System;
using System.Collections.Generic;
using UnityEngine;
using static CardDataSO;
using static IModifierOwner;

public class EnergyGenerator : MonoBehaviour
{
    [SerializeField] private GameLoopData _data;
    [SerializeField] private EnergyView energyView;
    [SerializeField] private int maxPlayerEnergy = 5;

    private readonly List<ColorType> playerCost = new List<ColorType>();
    private readonly List<ColorType> enemyCost = new List<ColorType>();
    private readonly List<GameObject> selectedEnergyObjects = new List<GameObject>();

    public int Capacity => maxPlayerEnergy;

    private void Awake()
    {
        if (_data != null)
            _data.Energy = this;
    }

    private void Start()
    {
        RefreshDisplay(UserType.player);
        RefreshDisplay(UserType.enemy);
    }

    private List<ColorType> GetPool(UserType side) => side == UserType.player ? playerCost : enemyCost;

    public int GetEnergyCount(UserType side) => GetPool(side).Count;
    public List<ColorType> CopyEnergy(UserType side) => new List<ColorType>(GetPool(side));

    public void AddEnergy(UserType side, ColorType color, int count = 1)
    {
        List<ColorType> pool = GetPool(side);
        int amount = Mathf.Clamp(count, 0, Capacity - pool.Count);
        for (int i = 0; i < amount; i++)
        {
            pool.Add(color);
            energyView.CreateEnergy(color, this, side);
        }
        if (amount > 0)
            RefreshDisplay(side);
    }

    public void ConvertToColorless(UserType side)
    {
        List<ColorType> pool = GetPool(side);
        if (side == UserType.player)
            ClearSelectedEnergy();

        for (int i = pool.Count - 1; i >= 0; i--)
            energyView.RemoveEnergy(energyView.GetEnergyObject(side, i));

        for (int i = 0; i < pool.Count; i++)
        {
            pool[i] = ColorType.colorless;
            energyView.CreateEnergy(ColorType.colorless, this, side);
        }
        RefreshDisplay(side);
    }

    public bool CanPay(UserType side, IReadOnlyList<Cost> costs) => CanPay(GetPool(side), costs);

    public static bool CanPay(IReadOnlyList<ColorType> pool, IReadOnlyList<Cost> costs)
    {
        if (costs == null || costs.Count == 0) return true;

        Dictionary<ColorType, int> required = CountColoredCosts(costs, out int genericCost);
        int remaining = pool.Count;
        int colorless = 0;
        foreach (ColorType color in pool)
        {
            if (color == ColorType.colorless)
                colorless++;
            else if (required.TryGetValue(color, out int amount) && amount > 0)
            {
                required[color]--;
                remaining--;
            }
        }

        foreach (int shortage in required.Values)
        {
            colorless -= shortage;
            remaining -= shortage;
        }
        return colorless >= 0 && remaining >= genericCost;
    }

    public bool TryPay(UserType side, IReadOnlyList<Cost> costs, ColorType? cardColor = null)
    {
        List<ColorType> pool = GetPool(side);
        if (!CanPay(pool, costs)) return false;
        if (costs == null || costs.Count == 0) return true;

        foreach (int index in SelectPayment(side, costs, cardColor))
            SpendEnergy(side, index);

        RefreshDisplay(side);
        return true;
    }

    public void SelectEnergy(GameObject energy)
    {
        if (selectedEnergyObjects.Contains(energy)) return;
        selectedEnergyObjects.Add(energy);
        energy.GetComponent<EnergySelectButton>().SetSelected(true);
        energyView.RepositionPlayerEnergy(selectedEnergyObjects);
    }

    public void DeselectEnergy(GameObject energy)
    {
        if (!selectedEnergyObjects.Remove(energy)) return;
        energy.GetComponent<EnergySelectButton>().SetSelected(false);
        energyView.RepositionPlayerEnergy(selectedEnergyObjects);
    }

    public void ClearSelectedEnergy()
    {
        foreach (GameObject energy in selectedEnergyObjects)
        {
            if (energy != null)
                energy.GetComponent<EnergySelectButton>().SetSelected(false);
        }
        selectedEnergyObjects.Clear();
        energyView.RepositionPlayerEnergy(selectedEnergyObjects);
    }

    public bool IsSelectedEnergy(CardInstance card)
    {
        if (card == null) return false;

        Cost[] costs = card.GetCardCost();
        int totalCost = 0;
        if (costs != null)
        {
            foreach (Cost cost in costs)
                totalCost += Mathf.Max(0, cost.cost);
        }
        if (selectedEnergyObjects.Count != totalCost) return false;

        var selectedColors = new List<ColorType>(totalCost);
        foreach (GameObject energy in selectedEnergyObjects)
            selectedColors.Add(energy.GetComponent<EnergySelectButton>().GetColor());
        return CanPay(selectedColors, costs);
    }

    public void ConsumeSelectedEnergy()
    {
        for (int i = playerCost.Count - 1; i >= 0; i--)
        {
            if (selectedEnergyObjects.Contains(energyView.GetEnergyObject(UserType.player, i)))
                SpendEnergy(UserType.player, i);
        }
        RefreshDisplay(UserType.player);
    }

    public void AutoSelectEnergy(CardInstance card)
    {
        if (card == null || selectedEnergyObjects.Count > 0 ||
            !CanPay(UserType.player, card.GetCardCost())) return;

        List<int> indices = SelectPayment(UserType.player, card.GetCardCost(), card.GetColorType());
        for (int i = indices.Count - 1; i >= 0; i--)
            SelectEnergy(energyView.GetEnergyObject(UserType.player, indices[i]));
    }

    private void SpendEnergy(UserType side, int index)
    {
        GameObject icon = energyView.GetEnergyObject(side, index);
        if (side == UserType.player)
            selectedEnergyObjects.Remove(icon);
        GetPool(side).RemoveAt(index);
        energyView.RemoveEnergy(icon);
    }

    private void RefreshDisplay(UserType side)
    {
        int count = GetEnergyCount(side);
        if (side == UserType.player)
        {
            energyView.RepositionPlayerEnergy(selectedEnergyObjects);
            energyView.UpdateEnergyCount(count, Capacity);
            _data?.player?.UpdateEnergyDisplay(count, Capacity);
        }
        else
        {
            energyView.RepositionEnemyEnergy();
            _data?.enemy?.UpdateEnergyDisplay(count, Capacity);
        }
    }

    public static List<Cost> GetDefenseCosts(IEnumerable<CardInstance> cards)
    {
        var costs = new List<Cost>();
        foreach (CardInstance card in cards)
        {
            if (card.GetCardType() == CardType.Block && card.GetCardCost() is Cost[] cardCosts)
                costs.AddRange(cardCosts);
        }
        return costs;
    }

    private static Dictionary<ColorType, int> CountColoredCosts(IReadOnlyList<Cost> costs, out int genericCost)
    {
        var required = new Dictionary<ColorType, int>();
        genericCost = 0;
        if (costs == null) return required;

        foreach (Cost cost in costs)
        {
            if (cost.cost <= 0) continue;
            if (cost.color == ColorType.colorless)
                genericCost += cost.cost;
            else
            {
                required.TryGetValue(cost.color, out int previous);
                required[cost.color] = previous + cost.cost;
            }
        }
        return required;
    }

    // Returns indices in descending order so removing energy does not shift later indices.
    private List<int> SelectPayment(UserType side, IReadOnlyList<Cost> costs, ColorType? cardColor)
    {
        List<ColorType> pool = GetPool(side);
        Dictionary<ColorType, int> required = CountColoredCosts(costs, out int genericCost);
        var selected = new bool[pool.Count];
        var handColors = new HashSet<ColorType>();
        EntityInstance owner = side == UserType.player ? _data?.player : _data?.enemy;
        if (owner != null)
        {
            foreach (CardInstance card in owner.HandCards)
            {
                if (card != null) handColors.Add(card.GetColorType());
            }
        }

        foreach (var cost in required)
        {
            int remaining = cost.Value;
            MarkEnergy(pool, selected, cost.Key, ref remaining);
            MarkEnergy(pool, selected, ColorType.colorless, ref remaining);
        }

        MarkEnergy(pool, selected, ColorType.colorless, ref genericCost);
        while (genericCost > 0)
        {
            int index = MostAvailable(pool, selected, color => !handColors.Contains(color));
            if (index < 0 && cardColor.HasValue)
                index = MostAvailable(pool, selected, color => color != cardColor.Value);
            if (index < 0)
                index = MostAvailable(pool, selected, color => true);
            selected[index] = true;
            genericCost--;
        }

        var indices = new List<int>();
        for (int i = pool.Count - 1; i >= 0; i--)
        {
            if (selected[i]) indices.Add(i);
        }
        return indices;
    }

    private static void MarkEnergy(List<ColorType> pool, bool[] selected, ColorType color, ref int remaining)
    {
        for (int i = 0; i < pool.Count && remaining > 0; i++)
        {
            if (selected[i] || pool[i] != color) continue;
            selected[i] = true;
            remaining--;
        }
    }

    private static int MostAvailable(List<ColorType> pool, bool[] selected, Predicate<ColorType> eligible)
    {
        int bestIndex = -1;
        int bestCount = 0;
        for (int i = 0; i < pool.Count; i++)
        {
            ColorType color = pool[i];
            if (selected[i] || !eligible(color)) continue;
            int count = 0;
            for (int j = i; j < pool.Count; j++)
            {
                if (!selected[j] && pool[j] == color) count++;
            }

            if (count > bestCount || (count == bestCount && (int)color < (int)pool[bestIndex]))
            {
                bestIndex = i;
                bestCount = count;
            }
        }
        return bestIndex;
    }
}
