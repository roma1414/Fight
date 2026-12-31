using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TargetRowUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text NameText;
    [SerializeField] private TMP_Text TeamText;
    [SerializeField] private TMP_Text OverallText;
    [SerializeField] private TMP_Text HealthText;
    [SerializeField] private TMP_Text ManaText;
    [SerializeField] private RectTransform EffectsContent;

    [SerializeField] private Color normalColor =
        new Color(0.15f, 0.15f, 0.15f, 1f);

    [SerializeField] private Color selectedColor =
        new Color(0.2f, 0.28f, 0.38f, 1f);

    public Target Target { get; private set; }

    private Action<TargetRowUI> onSelected;

    private void Awake()
    {
        button.onClick.AddListener(HandleClick);
    }

    public void Bind(Target target, Action<TargetRowUI> selectionCallback, Fight fight,
        Action<string> onEffectHover = null)
    {
        Target = target;
        onSelected = selectionCallback;
        Enums.TargetType targetType = target.GetTargetType();

        switch (targetType)
        {
            case Enums.TargetType.Self:
            case Enums.TargetType.Enemy:
            case Enums.TargetType.TeamMember:
            case Enums.TargetType.EnemiesWithStatuses:
            case Enums.TargetType.TeamMembersWithStatuses:
                {
                    NameText.text = target.GetName();
                    OverallText.text = target.GetOverall();
                    HealthText.text = target.GetHealth();
                    ManaText.text = target.GetMana();
                    break;
                }
            case Enums.TargetType.DeadFighter:
                {
                    NameText.text = target.GetName();
                    OverallText.text = target.GetOverall();
                    HealthText.text = "--";
                    ManaText.text = "--";
                    break;
                }
            default:
                {
                    NameText.text = target.GetName();
                    OverallText.text = "";
                    HealthText.text = "";
                    ManaText.text = "";
                    break;
                }
        }

        ConfigureName(target, fight);
        PopulateEffects(target.GetFighterTarget(), fight.GetRoundNumber(), onEffectHover);
        SetSelected(false);
    }

    private void ConfigureName(Target target, Fight fight)
    {
        Fighter fighter = target.GetFighterTarget();
        Enums.TargetType targetType = target.GetTargetType();
        bool isTeam = targetType == Enums.TargetType.Team || targetType == Enums.TargetType.EnemyTeam;
        int team = isTeam ? target.GetTargetTeam() : fighter != null ? fighter.GetTeam() : 0;
        NameText.color = team > 0 ? fight.GetTeamColor(team) : Color.white;

        bool showTeam = !isTeam && fighter != null;
        TeamText.gameObject.SetActive(showTeam);
        TeamText.text = "";
        if (showTeam)
        {
            bool alive = fighter.CheckIfAlive();
            TeamText.text = $"Team {fighter.GetTeam()}" + (alive ? "" : " / Defeated");
            TeamText.color = alive ? new Color(.7f, .7f, .7f) : new Color(1f, .6f, .6f);
        }

        NameText.rectTransform.offsetMin = new Vector2(6f, showTeam ? 22f : 4f);
        NameText.rectTransform.offsetMax = new Vector2(-4f, -4f);
    }

    private void HandleClick()
    {
        onSelected?.Invoke(this);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(HandleClick);
    }

    private void PopulateEffects(Fighter fighter, int round, Action<string> onEffectHover)
    {
        foreach (Transform child in EffectsContent)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        int count = fighter != null
            ? FighterEffectsUI.Populate(EffectsContent, fighter, round, NameText.font, onEffectHover)
            : 0;
        GridLayoutGroup grid = EffectsContent.GetComponent<GridLayoutGroup>();
        int rows = Mathf.CeilToInt((float)count / grid.constraintCount);
        float height = rows * grid.cellSize.y + Mathf.Max(0, rows - 1) * grid.spacing.y;
        LayoutElement layout = GetComponent<LayoutElement>();
        layout.preferredHeight = Mathf.Max(layout.minHeight, height + 12f);
    }

    public void SetSelected(bool selected)
    {
        background.color = selected ? selectedColor : normalColor;
    }
}
