using UnityEngine;
using UnityEngine.EventSystems;

public class EnergySelectButton : MonoBehaviour, IPointerClickHandler
{
    private EnergyGenerator energyGenerator;
    private CardDataSO.ColorType color;

    private bool isSelected = false;

    public void SetEnergyGenerator(
        EnergyGenerator generator,
        CardDataSO.ColorType energyColor)
    {
        energyGenerator = generator;
        color = energyColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (energyGenerator == null)
        {
            Debug.LogError("EnergyGenerator가 연결되지 않았습니다.");
            return;
        }

        if (isSelected)
        {
            energyGenerator.DeselectEnergy(gameObject, color);
            isSelected = false;
        }
        else
        {
            energyGenerator.SelectEnergy(gameObject, color);
            isSelected = true;
        }
    }
    public void SetSelected(bool selected)
    {
        isSelected = selected;
    }
    public CardDataSO.ColorType GetColor()
    {
        return color;
    }
}