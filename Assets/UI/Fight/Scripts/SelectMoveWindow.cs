using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
//using UnityEngine.UIElements;
using TMPro;
using System.Linq;
using UnityEngine.EventSystems;

public class SelectMoveWindow : MonoBehaviour
{
    [SerializeField] private Fight              Fight;
    [SerializeField] private Fighter            SelectedFighter;
    [SerializeField] private TMP_Text           NameText, RoundText, HealthText, ManaText, OverallText;
    [SerializeField] private ToggleGroup        BottomTabs, TopTabs;
    [SerializeField] private RectTransform      MovesContent, TargetsContent, TeamContainer;
    [SerializeField] private MoveRowUI          MoveRowPrefab;
    [SerializeField] private TargetRowUI        TargetRowPrefab;
    [SerializeField] private Image              Portrait, FighterCloseBackground, BuffPrefab, FighterBodyBackground, TeamBackground;
    [SerializeField] private FightersInfoPanel  FightersInfoPanel;
    [SerializeField] private GameObject         FighterCloseFighterPanel, FighterClosePanel, FighterBodyPanel, FighterBodyFighterPanel,
                                                TeamFighterPrefab, TeamPanel;
    [SerializeField] private Animator           FighterCloseAnimator, FighterBodyAnimator, TeamAnimator;
    [SerializeField] private List<string>       FighterCloseAnimations, FighterBodyAnimations, TeamAnimations;
    [SerializeField] private Move               ProtectMove;
    private bool                                SortDescending = true;
    private bool                                Advance = false;
    private List<Move>                          Moves = new List<Move>();
    private MoveRowUI                           SelectedMoveRow;
    public Move                                 SelectedMove { get; private set; }
    public event Action<Move>                   MoveSelectionChanged;
    private readonly List<MoveRowUI>            MoveRows = new List<MoveRowUI>();
    private MoveDescriptionTooltip              MoveTooltip;
    private MoveRowUI                           HoveredMoveRow;
    private TargetRowUI                         SelectedTargetRow;
    public Target                               SelectedTarget { get; private set; }
    private List<Target>                        Targets = new List<Target>();
    public event Action<Target>                 TargetSelectionChanged;
    private readonly List<TargetRowUI>          TargetRows = new List<TargetRowUI>();
    private List<FighterPanelData>              FighterPanels = new List<FighterPanelData>();
    private List<Image>                         SpawnedBuffImages = new List<Image>();
    private List<Coroutine>                     FighterPanelCoroutines = new List<Coroutine>();
    private Coroutine                           FighterDisplayCoroutine;
    private int                                 PreviousFighterCloseAnimation = -1, PreviousFighterBodyAnimation = -1, PreviousTeamAnimation = -1;
    private List<GameObject>                    SpawnedFighterPanels = new List<GameObject>();
    public const float                          FIGHTER_CLOSE_X_ZERO_POINT = -128f;
    public const float                          FIGHTER_CLOSE_BACKGROUND_MAX_OFFSET = -4500;
    public const float                          FIGHTER_BODY_X_ZERO_POINT = -128f;
    public const float                          FIGHTER_BODY_BACKGROUND_MAX_OFFSET = -1300f;
    private const float                         TEAM_CONTAINER_DEFAULT_Y = -80f;


    public void ConfigureFighterBody(Fighter fighter)
    {
        int team = fighter.GetTeam();
        FighterBodyBackground.sprite = Fight.GetMapArt().GetBackground(team);

        List<Fighter> teamList = Fight.GetTeamList(team);
        int teamSize = teamList.Count;
        float offsetPerFighter = 0f;
        if (teamSize > 1)
        {
            offsetPerFighter = (FIGHTER_BODY_BACKGROUND_MAX_OFFSET - FIGHTER_BODY_X_ZERO_POINT) / (teamSize - 1);
        }
        int fighterTeamIndex = teamList.IndexOf(fighter);
        float offset = FIGHTER_BODY_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = FighterBodyBackground.rectTransform.anchoredPosition;
        position.x = offset;
        FighterBodyBackground.rectTransform.anchoredPosition = position;

        Image fighterImage = FighterBodyFighterPanel.transform.Find("Fighter").GetComponent<Image>();
        fighterImage.sprite = null;
        Sprite fighterSprite = fighter.GetArt().GetBody();
        if (fighterSprite != null)
        {
            fighterImage.sprite = fighterSprite;
        }
        else
        {
            Debug.LogError($"Error! Fighter {fighter.GetName()} has no body sprite in ConfigureFighterBody!");
        }
        FighterPanelData fighterPanelData = new FighterPanelData(fighter, FighterBodyFighterPanel, null);
        FighterPanels.Add(fighterPanelData);
    }

    public void ConfigureFighterClose(Fighter fighter)
    {
        int team = fighter.GetTeam();
        FighterCloseBackground.sprite = Fight.GetMapArt().GetBackground(team);

        List<Fighter> teamList = Fight.GetTeamList(team);
        int teamSize = teamList.Count;
        float offsetPerFighter = 0f;
        if (teamSize > 1)
        {
            offsetPerFighter = (FIGHTER_CLOSE_BACKGROUND_MAX_OFFSET - FIGHTER_CLOSE_X_ZERO_POINT) / (teamSize - 1);
        }
        int fighterTeamIndex = teamList.IndexOf(fighter);
        float offset = FIGHTER_CLOSE_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = FighterCloseBackground.rectTransform.anchoredPosition;
        position.x = offset;
        FighterCloseBackground.rectTransform.anchoredPosition = position;

        Image fighterImage = FighterCloseFighterPanel.transform.Find("Fighter").GetComponent<Image>();
        fighterImage.sprite = null;
        Sprite fighterSprite = fighter.GetArt().GetBody();
        if (fighterSprite != null)
        {
            fighterImage.sprite = fighterSprite;
        }
        else
        {
            Debug.LogError($"Error! Fighter {fighter.GetName()} has no body sprite in ConfigureFighterClose!");
        }
        FighterPanelData fighterPanelData = new FighterPanelData(fighter, FighterCloseFighterPanel, null);
        FighterPanels.Add(fighterPanelData);
    }

    public void ConfigureSelectMovePanelForFighter(Fighter fighter)
    {
        SelectedFighter = fighter;

        Color teamColor = Fight.GetTeamColor(SelectedFighter.GetTeam());
        NameText.color = teamColor;

        NameText.text = SelectedFighter.GetName();
        RoundText.text = $"Round: {Fight.GetRoundNumber()}";
        HealthText.text = $"Health: {SelectedFighter.GetHealth()}";
        ManaText.text = $"Energy: {100f * ((float)SelectedFighter.GetMana() / (float)SelectedFighter.GetMaxMana()):F0}";
        OverallText.text = $"{SelectedFighter.GetOverallRating():F1}";

        FightersInfoPanel.Configure(Fight, SelectedFighter, NameText.font);

        Portrait.sprite = SelectedFighter.GetArt().GetBody();

        Toggle selectedTopTab = TopTabs.ActiveToggles().FirstOrDefault();
        OnTopTabClickEvent(selectedTopTab.name);
        // OnSubTabClickEvent will invert sort direction, so we invert it first
        SortDescending = !SortDescending;
        Toggle selectedBottomTab = BottomTabs.ActiveToggles().FirstOrDefault();
        OnBottomTabClickEvent(selectedBottomTab.name);
    }

    public void ConfigureTeam(int team)
    {
        TeamBackground.sprite = Fight.GetMapArt().GetBackground(team);
        List<Fighter> fighters = Fight.GetTeamToDisplay(team);

        TeamContainer.anchoredPosition = new Vector2(0f, TEAM_CONTAINER_DEFAULT_Y);

        for (int i = 0; i < fighters.Count; i++)
        {
            Fighter fighter = fighters[i];

            GameObject spawnedFighterPanel = Instantiate(
                TeamFighterPrefab,
                TeamContainer,
                false
            );

            SpawnedFighterPanels.Add(spawnedFighterPanel);
            FighterPanelData spawnedFighterPanelData = new FighterPanelData(fighter, spawnedFighterPanel, SpawnedFighterPanels);
            FighterPanels.Add(spawnedFighterPanelData);

            Image spawnedFighterImage = spawnedFighterPanel.transform.Find("Fighter").GetComponent<Image>();
            spawnedFighterImage.sprite = null;
            Sprite attackerSprite;
            if (fighter.CheckIfAlive() == true)
            {
                attackerSprite = fighter.GetArt().GetBody();
            }
            else
            {
                attackerSprite = fighter.GetArt().GetDefeated();
            }

            if (attackerSprite != null)
            {
                spawnedFighterImage.sprite = attackerSprite;
            }
            else
            {
                Debug.LogError($"Error! Fighter {fighter.GetName()} has no sprite in ConfigureTeam!");
            }
        }

        HorizontalLayoutGroup teamLayoutGroup = TeamContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthTeam = TeamContainer.rect.width - teamLayoutGroup.padding.left - teamLayoutGroup.padding.right;
        float totalTeamImageWidths = 0f;
        foreach (GameObject panel in SpawnedFighterPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalTeamImageWidths += rectTransform.rect.width;
        }
        float teamLayoutGroupSpacing = SpawnedFighterPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthTeam - totalTeamImageWidths) / (SpawnedFighterPanels.Count - 1))
            : 0f;

        teamLayoutGroup.spacing = teamLayoutGroupSpacing;
    }

    public IEnumerator DisplayFighterBody(Fighter fighter)
    {
        HidePanels();
        ConfigureFighterBody(fighter);
        FighterBodyPanel.SetActive(true);
        string animation = GetFighterBodyAnimation();
        FighterBodyAnimator.Play(animation, 0, 0f);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(4f);
    }

    public IEnumerator DisplayFighterClose(Fighter fighter)
    {
        HidePanels();
        ConfigureFighterClose(fighter);
        FighterClosePanel.SetActive(true);
        string animation = GetFighterCloseAnimation();
        FighterCloseAnimator.Play(animation, 0, 0f);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(4f);
    }

    private IEnumerator DisplayFightersWhileSelectingMoves()
    {
        Enums.SelectMoveAnimationType previousAnimationType = Enums.SelectMoveAnimationType.Fighter;

        // Randomize the order of the fighters to display
        List<Fighter> fighters = new List<Fighter>(Fight.GetFighters());
        for (int i = fighters.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);

            Fighter temp = fighters[i];
            fighters[i] = fighters[j];
            fighters[j] = temp;
        }
        int fighterIndex = 0;

        while (true)
        {
            if (fighterIndex > fighters.Count - 1)
            {
                fighterIndex = 0;
            }
            Fighter fighterToDisplay = fighters[fighterIndex];
            fighterIndex++;

            // We don't want two team animations in a row
            int randomRange = 3;
            if (previousAnimationType == Enums.SelectMoveAnimationType.Team)
            {
                randomRange = 2;
            }

            int randomNum = UnityEngine.Random.Range(0, randomRange);
            if (randomNum == 0)
            {
                previousAnimationType = Enums.SelectMoveAnimationType.Fighter;
                yield return DisplayFighterBody(fighterToDisplay);
            }
            else if (randomNum == 1)
            {
                previousAnimationType = Enums.SelectMoveAnimationType.Fighter;
                yield return DisplayFighterClose(fighterToDisplay);
            }
            else
            {
                previousAnimationType = Enums.SelectMoveAnimationType.Team;
                yield return DisplayTeam(fighterToDisplay);
            }
        }
    }

    public IEnumerator DisplayTeam(Fighter fighter)
    {
        HidePanels();
        ConfigureTeam(fighter.GetTeam());
        TeamPanel.SetActive(true);
        string animation = GetTeamAnimation();
        TeamAnimator.Play(animation, 0, 0f);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(4f);
    }

    public void StopFighterDisplayAnimations()
    {
        if (FighterDisplayCoroutine != null)
        {
            StopCoroutine(FighterDisplayCoroutine);
            FighterDisplayCoroutine = null;
        }

        HidePanels();
    }

    public string GetFighterBodyAnimation()
    {
        string animation = "";
        if (FighterBodyAnimations.Count == 0)
        {
            return animation;
        }

        List<string> possibleAnimations = new List<string>();
        for (int i = 0; i < FighterBodyAnimations.Count; i++)
        {
            if (i != PreviousFighterBodyAnimation)
            {
                possibleAnimations.Add(FighterBodyAnimations[i]);
            }
        }

        if (possibleAnimations.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleAnimations.Count);
            animation = possibleAnimations[index];
            PreviousFighterBodyAnimation = FighterBodyAnimations.IndexOf(animation);
            
            return animation;
        }

        return FighterBodyAnimations[0];
    }

    public string GetFighterCloseAnimation()
    {
        string animation = "";
        if (FighterCloseAnimations.Count == 0)
        {
            return animation;
        }

        List<string> possibleAnimations = new List<string>();
        for (int i = 0; i < FighterCloseAnimations.Count; i++)
        {
            if (i != PreviousFighterCloseAnimation)
            {
                possibleAnimations.Add(FighterCloseAnimations[i]);
            }
        }

        if (possibleAnimations.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleAnimations.Count);
            animation = possibleAnimations[index];
            PreviousFighterCloseAnimation = FighterCloseAnimations.IndexOf(animation);
            
            return animation;
        }

        return FighterCloseAnimations[0];
    }

    public List<Move> GetPossibleMoves(Enums.MoveType moveType)
    {
        List<Move> moves = SelectedFighter.GetMoves(moveType);
        List<Move> possibleMoves = new List<Move>();
        foreach(Move move in moves)
        {
            if (SelectedFighter.GetAI().CheckIfCanPerformMove(Fight, SelectedFighter, move))
            {
                possibleMoves.Add(move);
            }
        }
        
        return possibleMoves;
    }

    public string GetTeamAnimation()
    {
        string animation = "";
        if (TeamAnimations.Count == 0)
        {
            return animation;
        }

        List<string> possibleAnimations = new List<string>();
        for (int i = 0; i < TeamAnimations.Count; i++)
        {
            if (i != PreviousTeamAnimation)
            {
                possibleAnimations.Add(TeamAnimations[i]);
            }
        }

        if (possibleAnimations.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleAnimations.Count);
            animation = possibleAnimations[index];
            PreviousTeamAnimation = TeamAnimations.IndexOf(animation);
            
            return animation;
        }

        return TeamAnimations[0];
    }

    public IEnumerator GetUserMoveEvent(Fighter fighter, System.Action<MoveEvent> onMoveEventSelected)
    {
        SelectedFighter = fighter;
        //DynamicPanel.SetActive(false);
        //SelectMovePanel.SetActive(true);
        ConfigureSelectMovePanelForFighter(fighter);

        Advance = false;
        if (FighterDisplayCoroutine == null)
        {
            FighterDisplayCoroutine = StartCoroutine(DisplayFightersWhileSelectingMoves());
        }

        yield return WaitForSelection();

        MoveEvent moveEvent = new MoveEvent();
        moveEvent.AddFighter(SelectedFighter);
        moveEvent.AddMove(SelectedMove);
        moveEvent.AddRandomAdd(Fight.RandomAdd());
        moveEvent.SetMoveType(SelectedMove.GetMoveType());

        moveEvent.SetTargetType(SelectedMove.GetTargetType());
        if (SelectedMove == ProtectMove)
        {
            moveEvent.AddTarget(SelectedFighter);
        }
        else
        {
            switch (SelectedTarget.GetTargetType())
            {
                case Enums.TargetType.Enemy:
                case Enums.TargetType.EnemiesWithStatuses:
                case Enums.TargetType.TeamMember:
                case Enums.TargetType.TeamMembersWithStatuses:
                case Enums.TargetType.DeadFighter:
                    moveEvent.AddTarget(SelectedTarget.GetFighterTarget());
                    break;
                case Enums.TargetType.EnemyTeam:
                    {
                        List<Fighter> enemyTeam = Fight.GetTeamList(SelectedTarget.GetTargetTeam());
                        moveEvent.AddTargets(enemyTeam);
                        moveEvent.SetTargetTeam(SelectedTarget.GetTargetTeam());
                        break;
                    }
                case Enums.TargetType.AllEnemies:
                    {
                        List<Fighter> enemies = AI.GetEnemies(Fight, SelectedFighter);
                        moveEvent.AddTargets(enemies);
                        break;
                    }
                case Enums.TargetType.Team:
                    {
                        moveEvent.SetTargetTeam(SelectedTarget.GetTargetTeam());
                        List<Fighter> team = Fight.GetTeamList(SelectedFighter.GetTeam());
                        moveEvent.AddTargets(team);
                        moveEvent.SetTargetTeam(SelectedFighter.GetTeam());
                        break;
                    }
                case Enums.TargetType.Self:
                    moveEvent.AddTarget(SelectedFighter);
                    break;
                default:
                    Debug.LogError("Error! Unexpected SelectedTarget.GetTargetType() in GetUserMoveEvent!");
                    break;
            }
        }

        onMoveEventSelected(moveEvent);
    }

    private void HideMoveTooltip()
    {
        HoveredMoveRow = null;
        if (MoveTooltip != null)
        {
            MoveTooltip.Hide();
        }
    }

    public void HidePanels()
    {
        StopFighterPanelStatuses();
        FighterClosePanel.SetActive(false);
        FighterBodyPanel.SetActive(false);
        TeamPanel.SetActive(false);

        foreach (GameObject spawnedFighterPanel in SpawnedFighterPanels)
        {
            if (spawnedFighterPanel != null)
            {
                Destroy(spawnedFighterPanel.gameObject);
            }
        }
        SpawnedFighterPanels.Clear();

        FighterPanels.Clear();
    }

    public void OnAdvanceClickEvent()
    {
        if (SelectedMove != null && SelectedTarget != null)
        {
            Advance = true;
        }
    }

    public void OnBottomTabClickEvent(string tabName)
    {
        Toggle selected = BottomTabs.ActiveToggles().FirstOrDefault();
        if (tabName == selected.name)
        {
            SortDescending = !SortDescending;
        }

        SortMoves();
    }

    private void OnDisable()
    {
        HideMoveTooltip();
        MoveSelectionChanged -= OnMoveSelected;
        StopFighterDisplayAnimations();
    }

    private void OnDestroy()
    {
        if (MoveTooltip != null)
        {
            Destroy(MoveTooltip.gameObject);
        }
    }

    private void OnEnable()
    {
        MoveSelectionChanged += OnMoveSelected;
    }

    void OnMoveSelected(Move move)
    {
        if (move != null)
        {
            SelectedMove = move;
            Targets = new List<Target>();
            List<Fighter> FighterTargets = new List<Fighter>();

            switch (SelectedMove.GetTargetType())
            {
                case Enums.TargetType.Enemy:
                    {
                        if (SelectedMove.GetRequiredTargetStatusesList().Count > 0)
                        {
                            FighterTargets = SelectedFighter.GetAI().GetEnemiesWithStatuses(Fight, SelectedFighter, SelectedMove.GetRequiredTargetStatusesList());
                        }
                        else
                        {
                            FighterTargets = AI.GetEnemies(Fight, SelectedFighter);
                        }
                        break;
                    }
                case Enums.TargetType.EnemyTeam:
                    {
                        for (int i = 1; i <= 3; i++)
                        {
                            if (SelectedFighter.GetTeam() != i && i <= Fight.GetTeams() && Fight.GetTeamList(i).Count > 0)
                            {
                                Target target = new Target();
                                target.SetName($"Team {i}");
                                target.SetOverall("");
                                target.SetHealth("");
                                target.SetMana("");
                                target.SetTargetType(Enums.TargetType.EnemyTeam);
                                target.SetTargetTeam(i);
                                Targets.Add(target);
                            }
                        }
                        break;
                    }
                case Enums.TargetType.AllEnemies:
                    {
                        Target target = new Target();
                        target.SetName("All Enemies");
                        target.SetOverall("");
                        target.SetHealth("");
                        target.SetMana("");
                        target.SetTargetType(Enums.TargetType.AllEnemies);
                        Targets.Add(target);
                        break;
                    }
                case Enums.TargetType.EnemiesWithStatuses:
                    {
                        FighterTargets = SelectedFighter.GetAI().GetEnemiesWithStatuses(Fight, SelectedFighter, SelectedMove.GetRequiredTargetStatusesList());
                        break;
                    }
                case Enums.TargetType.TeamMember:
                    {
                        if (SelectedMove.GetRequiredTargetStatusesList().Count > 0)
                        {
                            if (SelectedFighter.CheckStatuses(SelectedMove.GetRequiredTargetStatusesList()))
                            {
                                FighterTargets.Add(SelectedFighter);
                            }
                            FighterTargets.AddRange(SelectedFighter.GetAI().GetTeammatesWithStatuses(Fight, SelectedFighter, SelectedMove.GetRequiredTargetStatusesList()));
                        }
                        else
                        {
                            FighterTargets.Add(SelectedFighter);
                            FighterTargets.AddRange(SelectedFighter.GetAI().GetTeammates(Fight, SelectedFighter));
                        }
                        break;
                    }
                case Enums.TargetType.Team:
                    {
                        Target target = new Target();
                        target.SetName($"Team {SelectedFighter.GetTeam()}");
                        target.SetOverall("");
                        target.SetHealth("");
                        target.SetMana("");
                        target.SetTargetType(Enums.TargetType.Team);
                        target.SetTargetTeam(SelectedFighter.GetTeam());
                        Targets.Add(target);
                        break;
                    }
                case Enums.TargetType.TeamMembersWithStatuses:
                    {
                        if (SelectedFighter.CheckStatuses(SelectedMove.GetRequiredTargetStatusesList()))
                        {
                            FighterTargets.Add(SelectedFighter);
                        }
                        FighterTargets = SelectedFighter.GetAI().GetTeammatesWithStatuses(Fight, SelectedFighter, SelectedMove.GetRequiredTargetStatusesList());
                        break;
                    }
                case Enums.TargetType.Self:
                    {
                        Target target = new Target();
                        target.SetName("Self");
                        target.SetFighterTarget(SelectedFighter);
                        target.SetOverall($"{SelectedFighter.GetOverallRating():F1}");
                        target.SetHealth(SelectedFighter.GetHealth().ToString());
                        target.SetMana($"{100f * (float)SelectedFighter.GetMana() / (float)SelectedFighter.GetMaxMana():f0}");
                        target.SetTargetType(Enums.TargetType.Self);
                        Targets.Add(target);
                        break;
                    }
                case Enums.TargetType.DeadFighter:
                    {
                        FighterTargets = Fight.GetDeadFighters();
                        break;
                    }
                default:
                    Debug.LogError("Error! Unexpected SelectedMove.GetTargetType() in MoveSelectionChanged!");
                    break;
            }

            foreach (Fighter target in FighterTargets)
            {
                Target targetInfo = new Target();
                targetInfo.SetName(target.GetName());
                targetInfo.SetHealth(target.GetHealth().ToString());
                targetInfo.SetMana($"{100f * (float)target.GetMana() / (float)target.GetMaxMana():f0}");
                targetInfo.SetFighterTarget(target);
                if (SelectedMove.GetTargetType() == Enums.TargetType.DeadFighter)
                {
                    targetInfo.SetTargetType(Enums.TargetType.DeadFighter);
                    targetInfo.SetOverall($"{target.GetOverallRating(true):F1}");
                }
                else if (target.GetTeam() == SelectedFighter.GetTeam())
                {
                    targetInfo.SetTargetType(Enums.TargetType.TeamMember);
                    targetInfo.SetOverall($"{target.GetOverallRating():F1}");
                }
                else
                {
                    targetInfo.SetTargetType(Enums.TargetType.Enemy);
                    targetInfo.SetOverall($"{target.GetOverallRating():F1}");
                }
                Targets.Add(targetInfo);
            }

            //TargetsListView.itemsSource = Targets;
            //TargetsListView.Rebuild();
            PopulateTargets(Targets);
        }
        else
        {
            Targets = new List<Target>();
            //TargetsListView.itemsSource = Targets;
            //TargetsListView.Rebuild();
            PopulateTargets(Targets);
        }
    }

    public void OnTopTabClickEvent(string tabName)
    {
        Toggle selected = TopTabs.ActiveToggles().FirstOrDefault();
        Enums.MoveType moveType = Enums.MoveType.Offensive;
        switch (tabName)
        {
            case "OffensiveTab":
                moveType = Enums.MoveType.Offensive;
                break;
            case "MedicalTab":
                moveType = Enums.MoveType.Medical;
                break;
            case "PowerUpTab":
                moveType = Enums.MoveType.PowerUp;
                break;
            case "SummonTab":
                moveType = Enums.MoveType.Summon;
                break;
            case "SubTab":
                moveType = Enums.MoveType.Substitution;
                break;
            case "OtherTab":
                moveType = Enums.MoveType.Protect;
                break;
            default:
                //Debug.LogError("Error! Unexpected CurrentlySelectedTab.name in UpdateMovesForTab!");
                Debug.LogError($"Unexpected top tab name: '{tabName}'", selected);
                break;
        }

        Moves = GetPossibleMoves(moveType);
        //MovesListView.itemsSource = Moves;
        SortMoves();
        //MoveSelectionChanged(MovesListView.selectedItems);
    }

    public void OnSkipClickEvent()
    {
        SelectedMove = ProtectMove;
        Advance = true;
    }

    public IEnumerator PlayStatus(Image image, AnimationData animation)
    {
        image.enabled = false;

        Sprite[] frames = animation.GetFrames();
        float frameDuration = 1f / animation.GetFramesPerSecond();

        int index = UnityEngine.Random.Range(0, animation.GetFrames().Length);//startingIndex;
        while (index < frames.Length)
        {
            image.sprite = frames[index];
            image.enabled = true;

            yield return WaitForAttack(frameDuration);

            if (index == frames.Length - 1)
            {
                index = 0;
            }
            else
            {
                index++;
            }
        }

        image.sprite = null;
        image.enabled = false;
    }

    public void PopulateMoves(IEnumerable<Move> moves)
    {
        HideMoveTooltip();
        SelectedMoveRow = null;
        SelectedMove = null;

        foreach (MoveRowUI row in MoveRows)
        {
            // Hide immediately; Destroy runs at the end of the frame.
            row.gameObject.SetActive(false);
            Destroy(row.gameObject);
        }

        MoveRows.Clear();

        foreach (Move move in moves)
        {
            if (move == null)
                continue;

            MoveRowUI row = Instantiate(MoveRowPrefab, MovesContent);
            row.Bind(move, SelectedFighter, SelectMoveRow);
            row.Hovered += ShowMoveTooltip;
            row.HoverEnded += OnMoveHoverEnded;
            MoveRows.Add(row);
        }

        // Select the first row automatically when the list isn't empty.
        if (MoveRows.Count > 0)
            SelectMoveRow(MoveRows[0]);
        else
            MoveSelectionChanged?.Invoke(null);
    }

    private void OnMoveHoverEnded(MoveRowUI row)
    {
        if (HoveredMoveRow == row)
        {
            HideMoveTooltip();
        }
    }

    public void PopulateTargets(IEnumerable<Target> targets)
    {
        SelectedTargetRow = null;
        SelectedTarget = null;

        foreach (TargetRowUI row in TargetRows)
        {
            // Hide immediately; Destroy runs at the end of the frame.
            row.gameObject.SetActive(false);
            Destroy(row.gameObject);
        }

        TargetRows.Clear();

        foreach (Target target in targets)
        {
            if (target == null)
                continue;

            TargetRowUI row = Instantiate(TargetRowPrefab, TargetsContent);
            row.Bind(target, SelectTargetRow, Fight.GetRoundNumber(), FightersInfoPanel.ShowEffectDescription);
            TargetRows.Add(row);
        }

        // Select the first row automatically when the list isn't empty.
        if (TargetRows.Count > 0)
            SelectTargetRow(TargetRows[0]);
        else
            TargetSelectionChanged?.Invoke(null);
    }

    private void SelectMoveRow(MoveRowUI row)
    {
        if (SelectedMoveRow == row)
            return;

        if (SelectedMoveRow != null)
            SelectedMoveRow.SetSelected(false);

        SelectedMoveRow = row;
        SelectedMove = row.Move;
        SelectedMoveRow.SetSelected(true);

        MoveSelectionChanged?.Invoke(SelectedMove);
    }

    private void SelectTargetRow(TargetRowUI row)
    {
        if (SelectedTargetRow == row)
            return;

        if (SelectedTargetRow != null)
            SelectedTargetRow.SetSelected(false);

        SelectedTargetRow = row;
        SelectedTarget = row.Target;
        SelectedTargetRow.SetSelected(true);

        TargetSelectionChanged?.Invoke(SelectedTarget);
    }

    private void ShowMoveTooltip(MoveRowUI row, PointerEventData eventData)
    {
        if (!isActiveAndEnabled || row.Move == null || string.IsNullOrWhiteSpace(row.Move.GetDescription()))
        {
            HideMoveTooltip();
            return;
        }

        if (MoveTooltip == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                return;
            }

            MoveTooltip = MoveDescriptionTooltip.Create(canvas, NameText.font);
        }

        HoveredMoveRow = row;
        MoveTooltip.Show(row.Move.GetName(), row.Move.GetDescription(), eventData.position, eventData.enterEventCamera);
    }

    public void SortMoves()
    {
        Toggle selected = BottomTabs.ActiveToggles().FirstOrDefault();

        switch (selected.name)
        {
            case "NameTab":
                {
                    if (SortDescending)
                    {
                        Moves.Sort((left, right) => right.GetName().CompareTo(left.GetName())); // Sort in descending order. I think...
                    }
                    else
                    {
                        Moves.Sort((left, right) => left.GetName().CompareTo(right.GetName())); // Sort in ascending order. I think...
                    }
                    break;
                }
            case "LevelTab":
                {
                    if (SortDescending)
                    {
                        Moves.Sort((left, right) => right.GetLevel().CompareTo(left.GetLevel())); // Sort in descending order. I think...
                    }
                    else
                    {
                        Moves.Sort((left, right) => left.GetLevel().CompareTo(right.GetLevel())); // Sort in ascending order. I think...
                    }
                    break;
                }
            case "ManaTab":
                {
                    if (SortDescending)
                    {
                        Moves.Sort((left, right) => right.GetMana().CompareTo(left.GetMana())); // Sort in descending order. I think...
                    }
                    else
                    {
                        Moves.Sort((left, right) => left.GetMana().CompareTo(right.GetMana())); // Sort in ascending order. I think...
                    }
                    break;
                }
            case "TargetTab":
                {
                    if (SortDescending)
                    {
                        Moves.Sort((left, right) => right.GetTargetType().CompareTo(left.GetTargetType())); // Sort in descending order. I think...
                    }
                    else
                    {
                        Moves.Sort((left, right) => left.GetTargetType().CompareTo(right.GetTargetType())); // Sort in ascending order. I think...
                    }
                    break;
                }
            case "TypeTab":
                {
                    if (SortDescending)
                    {
                        Moves.Sort((left, right) => right.GetMoveType().CompareTo(left.GetMoveType())); // Sort in descending order. I think...
                    }
                    else
                    {
                        Moves.Sort((left, right) => left.GetMoveType().CompareTo(right.GetMoveType())); // Sort in ascending order. I think...
                    }
                    break;
                }
            default:
                Debug.LogError("Error! Unexpected CurrentlySelectedSubTab.name in SortMoves!");
                break;
        }

        //MovesListView.Rebuild();
        PopulateMoves(Moves);
    }

    private void SpawnFighterPanelBuff(FighterPanelData fighterPanelData, Move move)
    {
        AnimationData animation = move.GetLoopAnimationData();
        if (animation == null ||
            animation.GetFrames() == null ||
            animation.GetFrames().Length == 0 ||
            animation.GetFramesPerSecond() <= 0f)
        {
            return;
        }

        GameObject panel = fighterPanelData.GetFighterPanel();
        if (panel == null)
        {
            return;
        }

        RectTransform buffsContainer = panel.transform.Find("BuffsContainer") as RectTransform;
        if (buffsContainer == null || BuffPrefab == null)
        {
            Debug.LogError($"Cannot display PowerUps on {panel.name}: BuffsContainer or BuffPrefab is missing.", panel);
            return;
        }

        buffsContainer.gameObject.SetActive(true);
        Image image = Instantiate(BuffPrefab, buffsContainer, false);
        // Keep the effect aligned with containers that use a top pivot (statements).
        image.rectTransform.pivot = buffsContainer.pivot;
        image.raycastTarget = false;
        SpawnedBuffImages.Add(image);

        Coroutine coroutine = StartCoroutine(PlayStatus(image, animation));
        FighterPanelCoroutines.Add(coroutine);
    }

    public void StartFighterPanelStatuses()
    {
        StopFighterPanelStatuses();

        foreach (FighterPanelData fighterPanelData in FighterPanels)
        {
            foreach (PowerUp powerUp in fighterPanelData.GetFighter().GetPowerUps())
            {
                SpawnFighterPanelBuff(fighterPanelData, powerUp.GetPowerUpMove());
            }

            foreach (Status status in fighterPanelData.GetFighter().GetStatuses())
            {
                SpawnFighterPanelBuff(fighterPanelData, status.GetMove());
            }
        }
    }

    public void StopFighterPanelStatuses()
    {
        foreach (Coroutine coroutine in FighterPanelCoroutines)
        {
            StopCoroutine(coroutine);
        }

        FighterPanelCoroutines.Clear();

        foreach (Image image in SpawnedBuffImages)
        {
            if (image != null)
            {
                image.gameObject.SetActive(false);
                Destroy(image.gameObject);
            }
        }

        SpawnedBuffImages.Clear();
    }

    private IEnumerator WaitForAttack(float seconds)
    {
        float remaining = seconds;

        while (remaining > 0f)
        {
            yield return null;

            remaining -= Time.deltaTime;
        }
    }

    public IEnumerator WaitForSelection()
    {
        yield return new WaitUntil(() => Advance == true);
    }
}
