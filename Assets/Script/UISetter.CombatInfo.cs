using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class UISetter
{
    [SerializeField] private Sprite combatDamageIcon;
    [SerializeField] private Sprite combatPowerIcon;
    [SerializeField] private Sprite combatDefenseIcon;

    private GameObject combatInfoPanel;
    private Graphic[] defenseInfo;
    private bool playerAttacking;
    private TMP_Text attackDamageText;
    private TMP_Text attackDurabilityText;
    private TMP_Text defensePowerText;
    private GameLoopData combatData;
    private FSMManager combatFsm;
    private CardUseManager combatCardUse;
    private EnemyAI combatEnemy;

    public TMP_FontAsset CombatFont => FSMuiText != null ? FSMuiText.font : TMP_Settings.defaultFontAsset;

    private void Start()
    {
        combatData = FindAnyObjectByType<GameLoopData>();
        combatFsm = FindAnyObjectByType<FSMManager>();
        combatCardUse = FindAnyObjectByType<CardUseManager>();
        combatEnemy = FindAnyObjectByType<EnemyAI>();
        if (canvas == null || combatData == null || combatFsm == null) return;

        var panel = CreateCombatRect("CombatInfoPanel", canvas.rootCanvas.transform, new Vector2(332, 322), new Vector2(-166, 27));
        panel.anchorMin = panel.anchorMax = new Vector2(1, 0.5f);
        combatInfoPanel = panel.gameObject;
        var backdrop = new Color32(60, 62, 67, 245);

        CreateCombatImage(panel, "DamageBackground", new Vector2(180, 60), new Vector2(75, 131), backdrop);
        CreateCombatIcon(panel, "DamageIcon", new Vector2(48, 48), new Vector2(56, 131), combatDamageIcon);
        attackDamageText = CreateCombatText(panel, "DamageText", new Vector2(42, 44), new Vector2(101, 131), 36);

        CreateCombatImage(panel, "PowerBackground", new Vector2(332, 90), new Vector2(0, 56), backdrop);
        CreateCombatIcon(panel, "PowerIcon", new Vector2(80, 80), new Vector2(-25, 56), combatPowerIcon);
        attackDurabilityText = CreateCombatText(panel, "PowerText", new Vector2(116, 77), new Vector2(76, 56.5f), 64);
        var versus = CreateCombatText(panel, "VSText", new Vector2(85, 77), new Vector2(-56.5f, -29.5f), 64);
        versus.alignment = TextAlignmentOptions.Center;
        versus.text = "VS";
        var defense = CreateCombatImage(panel, "DefenseBackground", new Vector2(332, 90), new Vector2(0, -116), backdrop);
        defense.rectTransform.localScale = new Vector3(1, -1, 1);
        var icon = CreateCombatIcon(panel, "DefenseIcon", new Vector2(80, 80), new Vector2(-25, -116), combatDefenseIcon);
        defensePowerText = CreateCombatText(panel, "DefenseText", new Vector2(115, 77), new Vector2(76.5f, -115.5f), 64);
        defenseInfo = new Graphic[] { versus, defense, icon, defensePowerText };
        combatInfoPanel.SetActive(false);
    }

    private void LateUpdate()
    {
        if (combatInfoPanel == null) return;
        GameState currentState = combatFsm.GetCurrState();
        CardInstance attack = combatData.currAttackCard;
        bool hasAttack = attack != null && attack.GetCardType() is CardDataSO.CardType.Attack;
        if (combatInfoPanel.activeSelf != hasAttack) combatInfoPanel.SetActive(hasAttack);
        if (!hasAttack) return;

        SetAttackerSide(attack.owner == combatData.player);
        // The defender compares against Power. Attack is the amount applied to HP on hit.
        SetCombatNumber(attackDurabilityText, attack.GetPower());
        SetCombatNumber(attackDamageText, attack.GetAttack());

        bool canShowDefense = currentState is PlayerTryBlockPhaseState or EnemyTryBlockPhaseState;
        foreach (Graphic graphic in defenseInfo)
            if (graphic.enabled != canShowDefense) graphic.enabled = canShowDefense;
        if (canShowDefense)
        {
            int defense = attack.owner == combatData.enemy
                ? combatCardUse.GetDefensePreview()
                : combatEnemy.GetDefensePreview();
            SetCombatNumber(defensePowerText, defense);
        }
    }

    private void SetAttackerSide(bool playerIsAttacking)
    {
        if (playerAttacking == playerIsAttacking) return;
        playerAttacking = playerIsAttacking;
        foreach (RectTransform element in combatInfoPanel.transform)
        {
            Vector2 position = element.anchoredPosition;
            element.anchoredPosition = new Vector2(position.x, -position.y);
        }
    }

    private static void SetCombatNumber(TMP_Text field, int value)
    {
        if (!int.TryParse(field.text, out int previous) || previous != value)
            field.text = value.ToString();
    }

    private static RectTransform CreateCombatRect(string name, Transform parent, Vector2 size, Vector2 position)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
        return rect;
    }

    private static Image CreateCombatImage(Transform parent, string name, Vector2 size, Vector2 position, Color color)
    {
        var image = CreateCombatRect(name, parent, size, position).gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static Image CreateCombatIcon(Transform parent, string name, Vector2 size, Vector2 position, Sprite sprite)
    {
        var icon = CreateCombatImage(parent, name, size, position, sprite != null ? Color.white : new Color32(125, 127, 132, 255));
        icon.sprite = sprite;
        icon.preserveAspect = true;
        return icon;
    }

    private TMP_Text CreateCombatText(Transform parent, string name, Vector2 size, Vector2 position, float fontSize)
    {
        var label = CreateCombatRect(name, parent, size, position).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = CombatFont;
        label.enableAutoSizing = true;
        label.fontSizeMin = fontSize * 0.65f;
        label.fontSizeMax = fontSize;
        label.enableWordWrapping = false;
        label.alignment = TextAlignmentOptions.MidlineRight;
        label.raycastTarget = false;
        return label;
    }
}
