
using System.Collections.Generic;
using UnityEngine;
using static CardDataSO;

public class EnergyGenerator : MonoBehaviour
{
    [SerializeField] private GameLoopData _data;
    [SerializeField] private EnergyView energyView;
    [SerializeField] private int maxPlayerEnergy = 5;

    // 플레이어와 적이 보유한 에너지 색상
    private List<ColorType> playerCost = new List<ColorType>();
    private List<ColorType> enemyCost = new List<ColorType>();

    // 선택된 에너지 색상별 개수
    [System.Serializable]
    public struct EnergyCount
    {
        public int red;
        public int green;
        public int blue;
        public int white;
        public int black;
        public int any;
    }

    private EnergyCount currSelectedEnergy;

    // 선택된 에너지 오브젝트
    private List<GameObject> selectedEnergyObjects = new List<GameObject>();

    // 현재 플레이어 에너지가 최대치인지 확인
    public bool IsFull()
    {
        return playerCost.Count >= maxPlayerEnergy;
    }
    public bool IsFullEnemy()
    {
        return enemyCost.Count >= maxPlayerEnergy;
    }
    // 플레이어 에너지 추가
    public void AddPlayerEnergy(ColorType color)
    {
        if (IsFull()) return;

        playerCost.Add(color);

        energyView.CreatePlayerEnergy(color, this);
        energyView.RepositionEnergy(selectedEnergyObjects);
        energyView.UpdateEnergyCount(playerCost.Count, maxPlayerEnergy);
    }

    // 적 에너지 추가
    public void AddEnemyEnergy(ColorType color)
    {
        enemyCost.Add(color);

        energyView.CreateEnemyEnergy(color, this);
    }

    // 에너지 선택
    public void SelectEnergy(GameObject energy, ColorType color)
    {
        if (selectedEnergyObjects.Contains(energy)) return;

        ChangeEnergyCount(color, 1);
        selectedEnergyObjects.Add(energy);

        EnergySelectButton button =
            energy.GetComponent<EnergySelectButton>();

        if (button != null)
            button.SetSelected(true);

        energyView.RepositionEnergy(selectedEnergyObjects);
    }

    // 에너지 선택 해제
    public void DeselectEnergy(GameObject energy, ColorType color)
    {
        if (!selectedEnergyObjects.Contains(energy)) return;

        ChangeEnergyCount(color, -1);
        selectedEnergyObjects.Remove(energy);

        EnergySelectButton button =
            energy.GetComponent<EnergySelectButton>();

        if (button != null)
            button.SetSelected(false);

        energyView.RepositionEnergy(selectedEnergyObjects);
    }

    // 사용 에너지 제거
    public void ConsumeSelectedEnergy()
    {
        foreach (GameObject energy in selectedEnergyObjects)
        {
            if (energy == null) continue;

            EnergySelectButton button =
                energy.GetComponent<EnergySelectButton>();

            if (button != null)
                playerCost.Remove(button.GetColor());

            energyView.RemoveEnergy(energy);
        }

        selectedEnergyObjects.Clear();
        currSelectedEnergy = default;

        energyView.RepositionEnergy(selectedEnergyObjects);
        energyView.UpdateEnergyCount(playerCost.Count, maxPlayerEnergy);
    }


    public void RemoveAllEnemyEnergy()
    {
        for (int i = energyView.transform
            .Find("EnemyEnergyList/List").childCount - 1; i >= 0; i--)
        {
            energyView.RemoveEnergy(
                energyView.transform
                    .Find("EnemyEnergyList/List").GetChild(i).gameObject
            );
        }

        enemyCost.Clear();
    }

    public void RemoveAllPlayerEnergy()
    {
        ClearSelectedEnergy();

        for (int i = energyView.GetPlayerEnergyCount() - 1; i >= 0; i--)
        {
            energyView.RemoveEnergy(
                energyView.GetPlayerEnergyObject(i)
            );
        }

        playerCost.Clear();

        energyView.UpdateEnergyCount(playerCost.Count, maxPlayerEnergy);
    }


    // 선택된 에너지 개수 변경
    private void ChangeEnergyCount(ColorType color, int amount)
    {
        switch (color)
        {
            case ColorType.red:
                currSelectedEnergy.red += amount;
                break;

            case ColorType.green:
                currSelectedEnergy.green += amount;
                break;

            case ColorType.blue:
                currSelectedEnergy.blue += amount;
                break;

            case ColorType.white:
                currSelectedEnergy.white += amount;
                break;

            case ColorType.black:
                currSelectedEnergy.black += amount;
                break;

            case ColorType.colorless:
                currSelectedEnergy.any += amount;
                break;
        }
    }
    public int GetEnergyCount(IModifierOwner.UserType ownerType)
    {
        if (ownerType == IModifierOwner.UserType.player)
            return playerCost.Count;

        if (ownerType == IModifierOwner.UserType.enemy)
            return enemyCost.Count;

        return 0;
    }
    // 특정 색상의 선택된 에너지 개수 반환
    private int GetSelectedColorCount(ColorType color)
    {
        switch (color)
        {
            case ColorType.red:     return currSelectedEnergy.red;
            case ColorType.green:   return currSelectedEnergy.green;
            case ColorType.blue:    return currSelectedEnergy.blue;
            case ColorType.white:   return currSelectedEnergy.white;
            case ColorType.black:   return currSelectedEnergy.black;
            case ColorType.colorless: return currSelectedEnergy.any;
        }
        return 0;
    }

    // 선택된 에너지가 카드 코스트를 충족하는지 확인
    public bool IsSelectedEnergy(CardInstance item)
    {
        //return true;


        if (item == null || selectedEnergyObjects.Count == 0) return false;

        Cost[] costs = item.GetCardCost();

        int selectedAny = currSelectedEnergy.any;
        int requiredColorEnergy = 0;
        int colorlessCost = 0;

        foreach (Cost cost in costs)
        {
            // 카드의 무색 코스트는 어떤 에너지든 사용 가능
            if (cost.color == ColorType.colorless)
            {
                colorlessCost += cost.cost;
                continue;
            }

            int selectedColor = GetSelectedColorCount(cost.color);
            int shortage = Mathf.Max(0, cost.cost - selectedColor);

            // 부족한 지정 색상은 무지개 에너지로 대체
            if (selectedAny < shortage)
                return false;

            selectedAny -= shortage;
            requiredColorEnergy += cost.cost;
        }

        // 지정 색상 코스트를 제외한 에너지가
        // 무색 코스트와 정확히 일치해야 함
        int remainingEnergy = selectedEnergyObjects.Count - requiredColorEnergy;

        return remainingEnergy == colorlessCost;
    }

    // 카드에 맞는 에너지 자동 선택
    public void AutoSelectEnergy(CardInstance item)
    {
        if (item == null || selectedEnergyObjects.Count > 0) return;

        Cost[] costs = item.GetCardCost();

        Dictionary<ColorType, int> requiredColors = new Dictionary<ColorType, int>();

        int colorlessCost = 0;

        // 코스트 집계
        foreach (Cost cost in costs)
        {
            if (cost.color == ColorType.colorless)
            {
                colorlessCost += cost.cost;
                continue;
            }

            if (!requiredColors.ContainsKey(cost.color))
                requiredColors.Add(cost.color, 0);

            requiredColors[cost.color] += cost.cost;
        }

        // 실제 보유 에너지와 UI 오브젝트 개수 확인
        if (playerCost.Count == 0 ||
            playerCost.Count != transformEnergyCount())
            return;

        // 전체 에너지 개수가 코스트보다 부족하면 중단
        int totalRequired = colorlessCost;

        foreach (var required in requiredColors)
            totalRequired += required.Value;

        if (playerCost.Count < totalRequired)
            return;

        // 지정 색상 부족분 계산
        int totalShortage = 0;

        foreach (var required in requiredColors)
        {
            int colorCount = 0;

            foreach (ColorType color in playerCost)
            {
                if (color == required.Key)
                    colorCount++;
            }

            totalShortage +=
                Mathf.Max(0, required.Value - colorCount);
        }

        // 무지개 에너지 개수로 모든 부족분을 충족할 수 있는지 확인
        int anyCount = 0;

        foreach (ColorType color in playerCost)
        {
            if (color == ColorType.colorless)
                anyCount++;
        }

        if (totalShortage > anyCount)
            return;

        // 실제 선택에 사용한 에너지 확인
        bool[] used = new bool[playerCost.Count];

        // 1. 지정 색상 에너지 먼저 선택
        foreach (var required in requiredColors)
        {
            int remaining = required.Value;

            // 해당 색상의 에너지부터 선택
            for (int i = 0; i < playerCost.Count; i++)
            {
                if (remaining <= 0)
                    break;

                if (used[i] || playerCost[i] != required.Key)
                    continue;

                used[i] = true;
                remaining--;
            }

            // 부족한 만큼 무지개 에너지 선택
            for (int i = 0; i < playerCost.Count; i++)
            {
                if (remaining <= 0)
                    break;

                if (used[i] ||
                    playerCost[i] != ColorType.colorless)
                    continue;

                used[i] = true;
                remaining--;
            }
        }

        // 2. 카드의 무색 코스트 선택
        for (int i = 0; i < colorlessCost; i++)
        {
            int index = FindAutoSelectEnergy(item, used);

            if (index == -1)
            {
                ClearSelectedEnergy();
                return;
            }

            used[index] = true;
        }

        // 3. 선택 대상으로 확정
        for (int i = 0; i < used.Length; i++)
        {
            if (!used[i])
                continue;

            SelectEnergy(
                GetPlayerEnergyObject(i),
                playerCost[i]
            );
        }
    }

    // 자동 선택에 사용할 에너지 우선순위
    private int FindAutoSelectEnergy(CardInstance item, bool[] used)
    {
        // 1. 무지개 에너지 우선
        for (int i = 0; i < playerCost.Count; i++)
        {
            if (!used[i] &&
                playerCost[i] == ColorType.colorless)
                return i;
        }

        // 현재 손패에 존재하는 카드 색상
        HashSet<ColorType> handColors = new HashSet<ColorType>();

        foreach (CardInstance card in _data.player.HandCards)
        {
            if (card == null)
                continue;

            handColors.Add(card.GetColorType());
        }

        // 2. 손패에 없는 색상 중 가장 많이 남은 에너지
        int index = FindMostRemainingEnergy(used,color => !handColors.Contains(color));

        if (index != -1) return index;

        // 3. 현재 사용하는 카드와 다른 색상 중 가장 많이 남은 에너지
        index = FindMostRemainingEnergy(used, color => color != item.GetColorType());

        if (index != -1) return index;

        // 4. 남아 있는 일반 색상 중 가장 많이 남은 에너지
        return FindMostRemainingEnergy(used, color => true);
    }

    // 조건에 맞는 색상 중 남은 에너지가 가장 많은 색상 반환
    private int FindMostRemainingEnergy(bool[] used, System.Predicate<ColorType> condition)
    {
        ColorType[] colors =
        {
            ColorType.red,
            ColorType.green,
            ColorType.blue,
            ColorType.white,
            ColorType.black
        };

        ColorType selectedColor = ColorType.colorless;
        int maxCount = 0;

        foreach (ColorType color in colors)
        {
            if (!condition(color))
                continue;

            int count = 0;

            for (int i = 0; i < playerCost.Count; i++)
            {
                if (used[i] || playerCost[i] != color)
                    continue;

                count++;
            }

            if (count > maxCount)
            {
                maxCount = count;
                selectedColor = color;
            }
        }

        if (maxCount == 0)
            return -1;

        // 선택된 색상의 실제 에너지 인덱스 반환
        for (int i = 0; i < playerCost.Count; i++)
        {
            if (!used[i] && playerCost[i] == selectedColor)
                return i;
        }

        return -1;
    }

    // 플레이어 에너지 오브젝트 반환
    private GameObject GetPlayerEnergyObject(int index)
    {
        return energyView.GetPlayerEnergyObject(index);
    }

    // 에너지 개수 확인
    private int transformEnergyCount()
    {
        return energyView.GetPlayerEnergyCount();
    }

    // 선택된 에너지 초기화
    public void ClearSelectedEnergy()
    {
        foreach (GameObject energy in selectedEnergyObjects)
        {
            if (energy == null)
                continue;

            EnergySelectButton button =
                energy.GetComponent<EnergySelectButton>();

            if (button != null)
                button.SetSelected(false);
        }

        selectedEnergyObjects.Clear();
        currSelectedEnergy = default;

        energyView.RepositionEnergy(selectedEnergyObjects);
    }

    public void ResetUI()
    {
        energyView.RepositionEnergy(selectedEnergyObjects);
    }
}
