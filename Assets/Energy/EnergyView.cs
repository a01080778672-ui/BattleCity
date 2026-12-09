
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnergyView : MonoBehaviour
{
    [Header("Energy Prefabs")]
    [SerializeField] private GameObject[] energyPrefabs;

    [Header("Energy UI")]
    [SerializeField] private TMP_Text allCountText;

    private Transform playerEnergyList;
    private Transform enemyEnergyList;

    private void Awake()
    {
        playerEnergyList = transform.Find("PlayerEnergyList/List");
        enemyEnergyList = transform.Find("EnemyEnergyList/List");

        if (allCountText == null)
        {
            allCountText = transform.Find(
                "PlayerEnergyList/EnergyCount/EnergyCountText"
            ).GetComponent<TMP_Text>();
        }
    }

    public void CreateEnergy(CardDataSO.ColorType color, EnergyGenerator generator, IModifierOwner.UserType side)
    {
        bool isPlayer = side == IModifierOwner.UserType.player;
        Transform parent = GetEnergyList(side);
        GameObject newEnergy = Instantiate(
            energyPrefabs[(int)color],
            parent
        );

        Vector3 pos = Vector3.zero;
        pos.x = 100 + ((parent.childCount - 1) * 100);

        newEnergy.transform.localPosition = pos;

        EnergySelectButton selectButton =
            newEnergy.GetComponent<EnergySelectButton>();

        selectButton.SetEnergyGenerator(generator, color);

        if (!isPlayer)
            selectButton.enabled = false;
    }

    // 플레이어 에너지 개수 표시
    public void UpdateEnergyCount(int current, int max)
    {
        allCountText.text = current + " / " + max;
    }

    // 선택 여부에 따른 에너지 위치 재배치
    public void RepositionPlayerEnergy(List<GameObject> selectedEnergyObjects)
    {
        int normalCount = 0;
        int selectedCount = 0;

        // 선택되지 않은 에너지 배치
        for (int i = 0; i < playerEnergyList.childCount; i++)
        {
            Transform energy = playerEnergyList.GetChild(i);

            if (selectedEnergyObjects.Contains(energy.gameObject))
                continue;

            Vector3 pos = energy.localPosition;
            pos.x = 100 + normalCount * 100;

            energy.localPosition = pos;

            normalCount++;
        }

        // 선택된 에너지 배치
        foreach (GameObject energy in selectedEnergyObjects)
        {
            if (energy == null)
                continue;

            Vector3 pos = energy.transform.localPosition;
            pos.x = 100 + normalCount * 100
                    + 40 + selectedCount * 100;

            energy.transform.localPosition = pos;

            selectedCount++;
        }


    }
    public void RemoveEnergy(GameObject energy)
    {
        energy.transform.SetParent(null);
        Destroy(energy);
    }

    public void RepositionEnemyEnergy()
    {
        for (int i = 0; i < enemyEnergyList.childCount; i++)
        {
            Transform icon = enemyEnergyList.GetChild(i);
            Vector3 position = icon.localPosition;
            position.x = 100 + i * 100;
            icon.localPosition = position;
        }
    }

    public GameObject GetEnergyObject(IModifierOwner.UserType side, int index)
    {
        return GetEnergyList(side).GetChild(index).gameObject;
    }

    private Transform GetEnergyList(IModifierOwner.UserType side)
    {
        return side == IModifierOwner.UserType.player ? playerEnergyList : enemyEnergyList;
    }
}
