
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

    // 플레이어 에너지 생성
    public void CreatePlayerEnergy(CardDataSO.ColorType color, EnergyGenerator generator)
    {
        Debug.Log(color);

        CreateEnergy(
            color,
            playerEnergyList,
            generator,
            true
        );
    }

    // 적 에너지 생성
    public void CreateEnemyEnergy(CardDataSO.ColorType color,EnergyGenerator generator)
    {
        CreateEnergy(
            color,
            enemyEnergyList,
            generator,
            false
        );
    }

    // 에너지 오브젝트 생성
    private void CreateEnergy(
        CardDataSO.ColorType color,
        Transform parent,
        EnergyGenerator generator,
        bool isPlayer)
    {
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
    public void RepositionEnergy(List<GameObject> selectedEnergyObjects)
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

    public int GetPlayerEnergyCount()
    {
        return playerEnergyList.childCount;
    }

    public GameObject GetPlayerEnergyObject(int index)
    {
        if (index < 0 || index >= playerEnergyList.childCount)
            return null;

        return playerEnergyList.GetChild(index).gameObject;
    }
}

