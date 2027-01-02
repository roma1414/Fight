using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.Linq;
using System;
//using GLTFast.Schema;
//using System.Numerics;

public class DynamicWindow : MonoBehaviour
{
    [SerializeField] private Fight          Fight;
    [SerializeField] private GameObject     FighterPanel, FightersPanel, DynamicTextPanel, StatementPanel, StatementTextPanel,
                                            StatementBackgroundPanel, TargetPanel, AttackersPrefab, TargetFighterPanel,
                                            TargetDefenderPrefab, MedicalsPrefab, FightersPrefab, TargetDefeatedPanel, StatementFighterPanel,
                                            FighterFighterPanel, FightersBackgroundPanel, TeamPanel, TeamFighterPrefab;
    [SerializeField] private Image          FighterBackground, FightersBackground, StatementBackground, 
                                            StatementFighter, AttacksPrefab, TargetBackground, FightersDodge,
                                            DefensesPrefab, FightersDeflect, StatementMotionBackground, TargetDodge, TargetDeflect,
                                            TargetAttacksPrefab, TargetDefensesPrefab, TeamAttacksPrefab, FightersDefendersMovementPrefab,
                                            TargetDefendersMovementPrefab, TargetHit, FightersHit, FightersDefendersDeflectPrefab, BuffPrefab,
                                            TeamBackground;
    [SerializeField] private TMP_Text       DynamicText, StatementText, StatementTitle;
    [SerializeField] private RectTransform  FightersContainer, AttackersContainer, AttacksContainer, DefensesContainer,
                                            FightersDefendersContainer, TargetDefendersContainer, TargetAttacksContainer,
                                            TargetDefensesContainer, TeamAttacksContainer, SummonersContainer, SummonsContainer,
                                            SummonAnimationsContainer, FightersDefendersMovementContainer, TargetDefendersMovementContainer,
                                            FightersDefeatedContainer, SummonsDefeatedContainer, FightersDefendersDeflectContainer,
                                            FightersMedicalsContainer, TeamFightersContainer;
    [SerializeField] private Animator       StatementAnimator, FighterAnimator, FightersAnimator, TargetAnimator, TeamAnimator;
    [SerializeField] private List<string>   StatementAnimations, FighterAnimations, TargetAnimations, FightersAnimations, TeamAnimations;
    [SerializeField] private AnimationData  HitAnimationData;
    private int                             PreviousStatementAnimation = -1, PreviousFighterAnimation = -1, PreviousTargetAnimation = -1,
                                            PreviousFightersAnimation = -1, PreviousTeamAnimation = -1;
    private List<GameObject>                SpawnedAttackerPanels = new List<GameObject>(), SpawnedDefenderPanels = new List<GameObject>(),
                                            SpawnedFightersPanels = new List<GameObject>(), SpawnedSummonPanels = new List<GameObject>(),
                                            SpawnedFightersDefeatedPanels = new List<GameObject>(), SpawnedSummonDefeatedPanels = new List<GameObject>(),
                                            SpawnedDefenderDeflectPanels = new List<GameObject>();
    private List<Image>                     SpawnedDefenseImages = new List<Image>(),
                                            SpawnedDefenderMovementImages = new List<Image>();
                                            /*SpawnedFighterImages = new List<Image>(), SpawnedTargetAttackImages = new List<Image>(),
                                            SpawnedTargetDefenseImages = new List<Image>();*/
    [System.NonSerialized]
    public List<FighterPanelData>           FighterPanels = new List<FighterPanelData>();
    private Coroutine                       TalkingCoroutine, MotionCoroutine, HitCoroutine;
    private List<Coroutine>                 MedicalCoroutines = new List<Coroutine>(), DefenseCoroutines = new List<Coroutine>();
    private readonly List<AttackAnimation>  ActiveAttacks = new List<AttackAnimation>();
    private readonly List<BuffAnimation>    ActiveBuffs = new List<BuffAnimation>();
    private bool                            AttacksPaused;
    public const float FIGHTER_BACKGROUND_MAX_OFFSET = -3950;
    public const float FIGHTER_X_ZERO_POINT = -128f;
    public const float STATEMENT_BACKGROUND_MAX_OFFSET = -3350f;
    public const float STATEMENT_FIGHTER_MAX_ANIMATION_OFFSET = 16f;
    public const float STATEMENT_FIGHTER_X_ZERO_POINT = -128f;
    public const float FIGHTERS_BACKGROUND_MAX_OFFSET = -2150;
    public const float FIGHTERS_X_ZERO_POINT = -128f;
    public const float TARGET_BACKGROUND_MAX_OFFSET = -2050;
    public const float TARGET_X_ZERO_POINT = 0f;
    public const float FIGHTERS_CONTAINER_DEFAULT_Y = -42f;
    public const float FIGHTER_CONTAINER_DEFAULT_Y = -300f;
    public const float ATTACKERS_CONTAINER_DEFAULT_Y = -100f;
    public const float TEAM_FIGHTERS_CONTAINER_DEFAULT_Y = -64f;

    private sealed class AttackAnimation
    {
        public readonly int MoveIndex;
        public readonly Image Image;
        public Coroutine Coroutine;

        public AttackAnimation(int moveIndex, Image image)
        {
            MoveIndex = moveIndex;
            Image = image;
        }
    }

    private sealed class BuffAnimation
    {
        public readonly Fighter Fighter;
        public readonly Move Move;
        public readonly Image Image;
        public Coroutine Coroutine;

        public BuffAnimation(Fighter fighter, Move move, Image image)
        {
            Fighter = fighter;
            Move = move;
            Image = image;
        }
    }


    private IEnumerator AnimateMotionStatement(Sprite[] frames)
    {
        int index = 0;
        while (true)
        {
            StatementMotionBackground.sprite = frames[index];
            index = (index + 1) % frames.Length;

            yield return new WaitForSeconds(0.12f);
        }
    }

    private IEnumerator AnimateTalking(Sprite[] frames)
    {
        int index = 0;
        while (true)
        {
            StatementFighter.sprite = frames[index];
            index = (index + 1) % frames.Length;

            yield return new WaitForSeconds(0.15f);
        }
    }

    public void ConfigureFightWindowForAttackAgainstTarget(MoveEvent moveEvent, Hit hit, Fighter target)
    {
        int targetTeam = target.GetTeam();
        TargetBackground.sprite = Fight.GetMapArt().GetBackground(targetTeam);
        
        TargetFighterPanel.gameObject.SetActive(true);
        FighterPanelData targetFighterPanelData = new FighterPanelData(target, TargetFighterPanel, null);
        FighterPanels.Add(targetFighterPanelData);
        RectTransform targetRectTransform = TargetFighterPanel.GetComponent<RectTransform>();
        targetRectTransform.anchoredPosition = new Vector2(0f, 0f);//new Vector2(0f, targetRectTransform.anchoredPosition.y);
        Image targetImage = TargetFighterPanel.transform.Find("Target").GetComponent<Image>();
        Sprite targetSprite = target.GetArt().GetBody();
        if (targetSprite != null)
        {
            targetImage.sprite = targetSprite;
        }
        else
        {
            Debug.LogError($"Error! Target fighter {target.GetName()} has no Body sprite!");
        }

        TargetDefeatedPanel.gameObject.SetActive(false);
        RectTransform targetDefeatedRectTransform = TargetDefeatedPanel.GetComponent<RectTransform>();
        targetDefeatedRectTransform.anchoredPosition = new Vector2(0f, 0f);
        Image targetDefeatedImage = TargetDefeatedPanel.transform.Find("TargetDefeated").GetComponent<Image>();
        Sprite targetDefeatedSprite = target.GetArt().GetDefeated();
        if (targetDefeatedSprite != null)
        {
            targetDefeatedImage.sprite = targetDefeatedSprite;
        }
        else
        {
            Debug.LogError($"Error! Target fighter {target.GetName()} has no Defeated sprite!");
        }

        TargetDefendersContainer.gameObject.SetActive(false);
        TargetDefendersContainer.anchoredPosition = new Vector2(0f, 0f);
        TargetDefendersMovementContainer.gameObject.SetActive(false);

        TargetDodge.color = target.GetDodgeColor();
        TargetDodge.gameObject.SetActive(false);
        Vector3 dodgeScale = TargetDodge.rectTransform.localScale;
        if (UnityEngine.Random.Range(0, 2) == 0)
        {
            dodgeScale.x = -1f;
        }
        else
        {
            dodgeScale.x = 1f;
        }
        TargetDodge.rectTransform.localScale = dodgeScale;

        TargetDeflect.gameObject.SetActive(false);
        Sprite targetDeflectSprite = target.GetArt().GetDeflect();
        TargetDeflect.sprite = targetDeflectSprite;
        Vector3 deflectScale = TargetDeflect.rectTransform.localScale;
        if (UnityEngine.Random.Range(0, 2) == 0)
        {
            dodgeScale.x = -1f;
        }
        else
        {
            dodgeScale.x = 1f;
        }
        TargetDeflect.rectTransform.localScale = dodgeScale;

        List<Fighter> targetTeamList = Fight.GetTeamList(targetTeam);
        int targetTeamSize = targetTeamList.Count;
        float offsetPerFighter = 0f;
        if (targetTeamSize > 1)
        {
            offsetPerFighter = (TARGET_BACKGROUND_MAX_OFFSET - TARGET_X_ZERO_POINT) / (targetTeamSize - 1);
        }
        int fighterTeamIndex = targetTeamList.IndexOf(target);
        float offset = TARGET_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = TargetBackground.rectTransform.anchoredPosition;
        position.x = offset;
        TargetBackground.rectTransform.anchoredPosition = position;

        // Defenders (not target)
        List<Fighter> defenders = new List<Fighter>();
        if (hit != null)
        {
            defenders = hit.GetDefenders();
            int randomMovementScale = UnityEngine.Random.Range(0, 2);
            for (int i = 0; i < defenders.Count; i++)
            {
                Fighter defender = defenders[i];
                if (defender != target)
                {
                    GameObject spawnedDefenderPanel = Instantiate(
                        TargetDefenderPrefab,
                        TargetDefendersContainer,
                        false
                    );

                    SpawnedDefenderPanels.Add(spawnedDefenderPanel);
                    FighterPanelData spawnedDefenderPanelData = new FighterPanelData(defender, spawnedDefenderPanel, SpawnedDefenderPanels);
                    FighterPanels.Add(spawnedDefenderPanelData);

                    Image spawnedDefenderImage = spawnedDefenderPanel.transform.Find("Defender").GetComponent<Image>();
                    spawnedDefenderImage.sprite = null;
                    Sprite defenderSprite = defender.GetArt().GetBody();
                    if (defenderSprite != null)
                    {
                        spawnedDefenderImage.sprite = defenderSprite;
                    }
                    else
                    {
                        Debug.LogError($"Error! Fighter {defender.GetName()} has no body sprite in ConfigureFightWindowForAttackAgainstTarget!");
                    }

                    // Instantiate the defender's movement image
                    Image spawnedDefenderMovementImage = Instantiate(TargetDefendersMovementPrefab, TargetDefendersMovementContainer, false);
                    SpawnedDefenderMovementImages.Add(spawnedDefenderMovementImage);
                    spawnedDefenderMovementImage.color = defender.GetDodgeColor();
                    Vector3 movementScale = spawnedDefenderMovementImage.rectTransform.localScale;
                    if (randomMovementScale == 0)
                    {
                        movementScale.x = -1f;
                    }
                    else
                    {
                        movementScale.x = 1f;
                    }
                    spawnedDefenderMovementImage.rectTransform.localScale = movementScale;
                }
            }
        }
        
        HorizontalLayoutGroup defendersLayoutGroup = TargetDefendersContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthDefenders = TargetDefendersContainer.rect.width - defendersLayoutGroup.padding.left - defendersLayoutGroup.padding.right;
        float totalDefenderPanelWidths = 0f;
        foreach (GameObject panel in SpawnedDefenderPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();            
            totalDefenderPanelWidths += rectTransform.rect.width;
        }
        float defenderLayoutGroupSpacing = SpawnedDefenderPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthDefenders - totalDefenderPanelWidths) / (SpawnedDefenderPanels.Count - 1))
            : 0f;

        defendersLayoutGroup.spacing = defenderLayoutGroupSpacing;

        //DynamicText.text = "";
    }

    public void ConfigureFightWindowForAttackAgainstTargets(MoveEvent moveEvent, Hit hit)
    {
        List<Fighter> attackers = moveEvent.GetFighters();
        List<Fighter> targets = moveEvent.GetTargets();
        int targetTeam = targets[0].GetTeam();
        FightersBackground.sprite = Fight.GetMapArt().GetBackground(targetTeam);
        RectTransform fightersBackgroundRectTransform = FightersBackgroundPanel.GetComponent<RectTransform>();
        fightersBackgroundRectTransform.anchoredPosition = new Vector2(0f, 0f);
        
        FightersContainer.gameObject.SetActive(true);
        FightersContainer.anchoredPosition = new Vector2(0f, FIGHTERS_CONTAINER_DEFAULT_Y);//new Vector2(0f, FightersContainer.anchoredPosition.y);
        FightersDefeatedContainer.gameObject.SetActive(false);

        FightersDefendersContainer.gameObject.SetActive(false);
        FightersDefendersContainer.anchoredPosition = new Vector2(0f, FIGHTERS_CONTAINER_DEFAULT_Y);
        FightersDefendersMovementContainer.gameObject.SetActive(false);
        FightersDefendersDeflectContainer.gameObject.SetActive(false);
        SummonersContainer.gameObject.SetActive(false);
        SummonsContainer.gameObject.SetActive(false);
        SummonsDefeatedContainer.gameObject.SetActive(false);
        SummonAnimationsContainer.gameObject.SetActive(false);
        AttackersContainer.anchoredPosition = new Vector2(0f, ATTACKERS_CONTAINER_DEFAULT_Y);

        FightersDodge.color = targets[0].GetDodgeColor();
        FightersDodge.gameObject.SetActive(false);
        Vector3 dodgeScale = FightersDodge.rectTransform.localScale;
        if (UnityEngine.Random.Range(0, 2) == 0)
        {
            dodgeScale.x = -1f;
        }
        else
        {
            dodgeScale.x = 1f;
        }
        FightersDodge.rectTransform.localScale = dodgeScale;

        FightersDeflect.gameObject.SetActive(false);
        FighterPanelData fightersDeflectPanelData = new FighterPanelData(targets[0], FightersDeflect.gameObject, SpawnedFightersPanels);
        FighterPanels.Add(fightersDeflectPanelData);
        Sprite targetDeflectSprite = targets[0].GetArt().GetDeflect();
        FightersDeflect.sprite = targetDeflectSprite;
        Vector3 deflectScale = FightersDeflect.rectTransform.localScale;
        if (UnityEngine.Random.Range(0, 2) == 0)
        {
            deflectScale.x = -1f;
        }
        else
        {
            deflectScale.x = 1f;
        }
        FightersDeflect.rectTransform.localScale = deflectScale;

        // Position the background based on the target's team and index within the team.
        List<Fighter> targetTeamList = Fight.GetTeamList(targetTeam);
        int targetTeamSize = targetTeamList.Count;
        float offsetPerFighter = 0f;
        if (targetTeamSize > 1)
        {
            offsetPerFighter = (FIGHTERS_BACKGROUND_MAX_OFFSET - FIGHTERS_X_ZERO_POINT) / (targetTeamSize - 1);
        }
        int fighterTeamIndex = targetTeamList.IndexOf(targets[0]);
        float offset = FIGHTERS_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = FightersBackground.rectTransform.anchoredPosition;
        position.x = offset;
        FightersBackground.rectTransform.anchoredPosition = position;

        // Instantiate the target panels.
        // Add the Fighter performing the medical move to the list of targets if it is not already included
        List<Fighter> displayTargets = new List<Fighter>(targets);
        if (moveEvent.CheckAddToDisplayTargets())
        {
            displayTargets.Add(attackers[0]);
        }
        for (int i = 0; i < displayTargets.Count; i++)
        {
            Fighter target = displayTargets[i];

            GameObject spawnedTargetPanel = Instantiate(
                FightersPrefab,
                FightersContainer,
                false
            );

            SpawnedFightersPanels.Add(spawnedTargetPanel);
            FighterPanelData spawnedFightersPanelData = new FighterPanelData(target, spawnedTargetPanel, SpawnedFightersPanels);
            FighterPanels.Add(spawnedFightersPanelData);

            Image spawnedTargetImage = spawnedTargetPanel.transform.Find("Fighters").GetComponent<Image>();
            spawnedTargetImage.sprite = null;
            Sprite targetSprite = target.GetArt().GetBody();
            if (targetSprite != null)
            {
                spawnedTargetImage.sprite = targetSprite;
            }
            else
            {
                Debug.LogError($"Error! Fighter {target.GetName()} has no body sprite in ConfigureFightWindowForAttack!");
            }

            GameObject spawnedTargetDefeatedPanel = Instantiate(
                FightersPrefab,
                FightersDefeatedContainer,
                false
            );

            SpawnedFightersDefeatedPanels.Add(spawnedTargetDefeatedPanel);

            Image spawnedTargetDefeatedImage = spawnedTargetDefeatedPanel.transform.Find("Fighters").GetComponent<Image>();
            spawnedTargetDefeatedImage.sprite = null;
            Sprite targetDefeatedSprite = target.GetArt().GetDefeated();
            if (targetDefeatedSprite != null)
            {
                spawnedTargetDefeatedImage.sprite = targetDefeatedSprite;
            }
            else
            {
                Debug.LogError($"Error! Fighter {target.GetName()} has no defeated sprite in ConfigureFightWindowForAttackAgainstTargets!");
            }
        }

        // Medical moves and PowerUps do not have attackers, so we skip this section for them
        Enums.MoveType moveType = moveEvent.GetMoveType();
        if (moveType != Enums.MoveType.Medical && moveType != Enums.MoveType.PowerUp)
        {
            for (int i = 0; i < attackers.Count; i++)
            {
                Fighter attacker = attackers[i];
                
                GameObject spawnedAttackerPanel = Instantiate(
                    AttackersPrefab,
                    AttackersContainer,
                    false
                );

                SpawnedAttackerPanels.Add(spawnedAttackerPanel);
                FighterPanelData spawnedAttackerPanelData = new FighterPanelData(attacker, spawnedAttackerPanel, SpawnedAttackerPanels);
                FighterPanels.Add(spawnedAttackerPanelData);

                Image spawnedAttackerImage = spawnedAttackerPanel.transform.Find("Attackers").GetComponent<Image>();
                spawnedAttackerImage.sprite = null;
                Sprite attackerSprite = attacker.GetArt().GetBack();
                if (attackerSprite != null)
                {
                    spawnedAttackerImage.sprite = attackerSprite;
                }
                else
                {
                    Debug.LogError($"Error! Fighter {attacker.GetName()} has no body sprite in ConfigureFightWindowForAttack!");
                }
            }
        }

        HorizontalLayoutGroup attackersLayoutGroup = AttackersContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthAttackers = AttackersContainer.rect.width - attackersLayoutGroup.padding.left - attackersLayoutGroup.padding.right;
        float totalAttackerPanelWidths = 0f;
        foreach (GameObject panel in SpawnedAttackerPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();            
            totalAttackerPanelWidths += rectTransform.rect.width;
        }
        float attackerLayoutGroupSpacing = SpawnedAttackerPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthAttackers - totalAttackerPanelWidths) / (SpawnedAttackerPanels.Count - 1))
            : 0f;

        attackersLayoutGroup.spacing = attackerLayoutGroupSpacing;

        HorizontalLayoutGroup targetsLayoutGroup = FightersContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthTargets = FightersContainer.rect.width - targetsLayoutGroup.padding.left - targetsLayoutGroup.padding.right;
        float totalTargetPanelWidths = 0f;
        foreach (GameObject panel in SpawnedFightersPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalTargetPanelWidths += rectTransform.rect.width;
        }
        float targetLayoutGroupSpacing = SpawnedFightersPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthTargets - totalTargetPanelWidths) / (SpawnedFightersPanels.Count - 1))
            : 0f;

        targetsLayoutGroup.spacing = targetLayoutGroupSpacing;

        HorizontalLayoutGroup targetsDefeatedLayoutGroup = FightersDefeatedContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthTargetsDefeated = FightersDefeatedContainer.rect.width - targetsDefeatedLayoutGroup.padding.left - targetsDefeatedLayoutGroup.padding.right;
        float totalTargetDefeatedPanelWidths = 0f;
        foreach (GameObject panel in SpawnedFightersDefeatedPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalTargetDefeatedPanelWidths += rectTransform.rect.width;
        }
        float targetDefeatedLayoutGroupSpacing = SpawnedFightersDefeatedPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthTargetsDefeated - totalTargetDefeatedPanelWidths) / (SpawnedFightersDefeatedPanels.Count - 1))
            : 0f;

        targetsDefeatedLayoutGroup.spacing = targetDefeatedLayoutGroupSpacing;

        // Defenders (not target). Only applicable when targets.Count == 1
        if (hit != null)
        {
            List<Fighter> defenders = hit.GetDefenders();
            int randomMovementScale = UnityEngine.Random.Range(0, 2);
            int randomDeflectScale = UnityEngine.Random.Range(0, 2);
            for (int i = 0; i < defenders.Count; i++)
            {
                Fighter defender = defenders[i];
                if (defender != targets[0])
                {
                    // Instantiate the defender
                    GameObject spawnedDefenderPanel = Instantiate(FightersPrefab, FightersDefendersContainer, false);
                    SpawnedDefenderPanels.Add(spawnedDefenderPanel);
                    FighterPanelData spawnedDefenderPanelData = new FighterPanelData(defender, spawnedDefenderPanel, SpawnedDefenderPanels);
                    FighterPanels.Add(spawnedDefenderPanelData);

                    Image spawnedDefenderImage = spawnedDefenderPanel.transform.Find("Fighters").GetComponent<Image>();
                    spawnedDefenderImage.sprite = null;
                    Sprite defenderSprite = defender.GetArt().GetBody();
                    if (defenderSprite != null)
                    {
                        spawnedDefenderImage.sprite = defenderSprite;
                    }
                    else
                    {
                        Debug.LogError($"Error! Fighter {defender.GetName()} has no body sprite in ConfigureFightWindowForAttackAgainstTarget!");
                    }

                    // Instantiate the defender's movement image
                    Image spawnedDefenderMovementImage = Instantiate(FightersDefendersMovementPrefab, FightersDefendersMovementContainer, false);
                    SpawnedDefenderMovementImages.Add(spawnedDefenderMovementImage);
                    spawnedDefenderMovementImage.color = defender.GetDodgeColor();
                    Vector3 movementScale = spawnedDefenderMovementImage.rectTransform.localScale;
                    if (randomMovementScale == 0)
                    {
                        movementScale.x = -1f;
                    }
                    else
                    {
                        movementScale.x = 1f;
                    }
                    spawnedDefenderMovementImage.rectTransform.localScale = movementScale;

                    // Instantiate the defender's deflect image
                    GameObject spawnedDefenderDeflectPanel = Instantiate(FightersPrefab, FightersDefendersDeflectContainer, false);
                    SpawnedDefenderDeflectPanels.Add(spawnedDefenderDeflectPanel);
                    FighterPanelData spawnedDefenderDeflectPanelData = new FighterPanelData(defender, spawnedDefenderDeflectPanel, SpawnedDefenderDeflectPanels);
                    FighterPanels.Add(spawnedDefenderDeflectPanelData);

                    Image spawnedDefenderDeflectImage = spawnedDefenderDeflectPanel.transform.Find("Fighters").GetComponent<Image>();
                    spawnedDefenderDeflectImage.sprite = defender.GetArt().GetDeflect();
                    Vector3 defenderDeflectScale = spawnedDefenderDeflectImage.rectTransform.localScale;
                    if (randomDeflectScale == 0)
                    {
                        defenderDeflectScale.x = -1f;
                    }
                    else
                    {
                        defenderDeflectScale.x = 1f;
                    }
                    spawnedDefenderDeflectImage.rectTransform.localScale = defenderDeflectScale;
                }
            }

            HorizontalLayoutGroup defendersLayoutGroup = FightersDefendersContainer.GetComponent<HorizontalLayoutGroup>();
            float availableWidthDefenders = FightersDefendersContainer.rect.width - defendersLayoutGroup.padding.left - defendersLayoutGroup.padding.right;
            float totalDefenderPanelWidths = 0f;
            foreach (GameObject panel in SpawnedDefenderPanels)
            {
                RectTransform rectTransform = panel.GetComponent<RectTransform>();            
                totalDefenderPanelWidths += rectTransform.rect.width;
            }
            float defenderLayoutGroupSpacing = SpawnedDefenderPanels.Count > 1
                ? Mathf.Min(0f, (availableWidthDefenders - totalDefenderPanelWidths) / (SpawnedDefenderPanels.Count - 1))
                : 0f;

            defendersLayoutGroup.spacing = defenderLayoutGroupSpacing;

            HorizontalLayoutGroup defendersMovementLayoutGroup = FightersDefendersMovementContainer.GetComponent<HorizontalLayoutGroup>();
            float availableWidthDefendersMovement = FightersDefendersMovementContainer.rect.width - defendersMovementLayoutGroup.padding.left - defendersMovementLayoutGroup.padding.right;
            float totalDefenderMovementWidths = 0f;
            foreach (Image image in SpawnedDefenderMovementImages)
            {
                totalDefenderMovementWidths += image.rectTransform.rect.width;
            }
            float defenderMovementLayoutGroupSpacing = SpawnedDefenderMovementImages.Count > 1
                ? Mathf.Min(0f, (availableWidthDefendersMovement - totalDefenderMovementWidths) / (SpawnedDefenderMovementImages.Count - 1))
                : 0f;

            defendersMovementLayoutGroup.spacing = defenderMovementLayoutGroupSpacing;

            HorizontalLayoutGroup defendersDeflectLayoutGroup = FightersDefendersDeflectContainer.GetComponent<HorizontalLayoutGroup>();
            float availableWidthDefendersDeflect = FightersDefendersDeflectContainer.rect.width - defendersDeflectLayoutGroup.padding.left - defendersDeflectLayoutGroup.padding.right;
            float totalDefenderDeflectWidths = 0f;
            foreach (GameObject panel in SpawnedDefenderDeflectPanels)
            {
                RectTransform rectTransform = panel.GetComponent<RectTransform>();
                totalDefenderDeflectWidths += rectTransform.rect.width;
            }
            float defenderDeflectLayoutGroupSpacing = SpawnedDefenderDeflectPanels.Count > 1
                ? Mathf.Min(0f, (availableWidthDefendersDeflect - totalDefenderDeflectWidths) / (SpawnedDefenderDeflectPanels.Count - 1))
                : 0f;

            defendersDeflectLayoutGroup.spacing = defenderDeflectLayoutGroupSpacing;
        }
        
        //DynamicText.text = "";
    }
    
    public void ConfigureFightWindowForAttacker(int index, MoveEvent moveEvent, bool includeTargets = false)
    {
        Fighter fighter = moveEvent.GetFighters()[index];
        int team = fighter.GetTeam();
        FighterBackground.sprite = Fight.GetMapArt().GetBackground(team);

        List<Fighter> teamList = Fight.GetTeamList(team);
        int teamSize = teamList.Count;
        float offsetPerFighter = 0f;
        if (teamSize > 1)
        {
            offsetPerFighter = (FIGHTER_BACKGROUND_MAX_OFFSET - FIGHTER_X_ZERO_POINT) / (teamSize - 1);
        }
        int fighterTeamIndex = teamList.IndexOf(fighter);
        float offset = FIGHTER_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = FighterBackground.rectTransform.anchoredPosition;
        position.x = offset;
        FighterBackground.rectTransform.anchoredPosition = position;

        Image fighterImage = FighterFighterPanel.transform.Find("Fighter").GetComponent<Image>();
        fighterImage.sprite = null;
        Sprite fighterSprite = fighter.GetArt().GetBody();
        if (fighterSprite != null)
        {
            fighterImage.sprite = fighterSprite;
        }
        else
        {
            Debug.LogError($"Error! Fighter {fighter.GetName()} has no body sprite in ConfigureFightWindowForAttacker!");
        }
        FighterPanelData fighterPanelData = new FighterPanelData(fighter, FighterFighterPanel, null);
        FighterPanels.Add(fighterPanelData);

        Move move = moveEvent.GetMoves()[index];
        bool isMedicalMoveOnSelf = moveEvent.CheckMedicalMoveOnSelf();
        string text = fighter.GetName() + " uses " + move.GetName();

        if (includeTargets)
        {
            List<Fighter> targets = moveEvent.GetTargets();

            Enums.TargetType targetType = moveEvent.GetTargetType();
            if (targetType == Enums.TargetType.Self || isMedicalMoveOnSelf)
                {
                    text += "!";
                }
            else
            {
                Enums.MoveType moveType = moveEvent.GetMoveType();

                if (moveType == Enums.MoveType.Medical || targetType == Enums.TargetType.DeadFighter)
                {
                    text += " on ";
                }
                else
                {
                    text += " against ";
                }

                switch (targetType)
                {
                    case Enums.TargetType.Enemy:
                    case Enums.TargetType.TeamMember:
                    case Enums.TargetType.DeadFighter:
                        {
                            Fighter target = targets[0];
                            text += target.GetName() + "!";
                            break;
                        }
                    case Enums.TargetType.EnemyTeam:
                        {
                            int targetTeam = moveEvent.GetTargetTeam();
                            text += "Team " + targetTeam + "!";
                            break;
                        }
                    case Enums.TargetType.AllEnemies:
                        {
                            text += "all enemies!";
                            break;
                        }
                    case Enums.TargetType.EnemiesWithStatuses:
                    case Enums.TargetType.TeamMembersWithStatuses:
                        {
                            text += Util.ListString(targets) + "!";
                            break;
                        }
                    case Enums.TargetType.Team:
                        {
                            int targetTeam = moveEvent.GetTargetTeam();
                            text += "all members of Team " + targetTeam + "!";
                            break;
                        }
                    default:
                        Debug.LogError("Error! Unexpected TargetType [" + targetType + "] in Fight.PrintAttackString!");
                        break;
                }
            }
        }
        else
        {
            text += "!";
        }
        
        DynamicText.text = text;
    }

    public void ConfigureFightWindowForAttackers(MoveEvent moveEvent)
    {
        List<Fighter> fighters = moveEvent.GetFighters();
        int team = fighters[0].GetTeam();
        FightersBackground.sprite = Fight.GetMapArt().GetBackground(team);
        RectTransform fightersBackgroundRectTransform = FightersBackgroundPanel.GetComponent<RectTransform>();
        fightersBackgroundRectTransform.anchoredPosition = new Vector2(0f, 0f);

        FightersDefeatedContainer.gameObject.SetActive(false);
        FightersDodge.gameObject.SetActive(false);
        FightersDeflect.gameObject.SetActive(false);
        FightersContainer.gameObject.SetActive(true);
        FightersContainer.anchoredPosition = new Vector2(0f, FIGHTERS_CONTAINER_DEFAULT_Y);

        List<Fighter> teamList = Fight.GetTeamList(team);
        int teamSize = teamList.Count;
        float offsetPerFighter = 0f;
        if (teamSize > 1)
        {
            offsetPerFighter = (FIGHTERS_BACKGROUND_MAX_OFFSET - FIGHTERS_X_ZERO_POINT) / (teamSize - 1);
        }
        int fighterTeamIndex = teamList.IndexOf(fighters[0]);
        float offset = FIGHTERS_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = FightersBackground.rectTransform.anchoredPosition;
        position.x = offset;
        FightersBackground.rectTransform.anchoredPosition = position;

        for (int i = 0; i < fighters.Count; i++)
        {
            Fighter fighter = fighters[i];

            GameObject spawnedFighterPanel = Instantiate(
                FightersPrefab,
                FightersContainer,
                false
            );

            SpawnedFightersPanels.Add(spawnedFighterPanel);
            FighterPanelData spawnedFighgerPanelData = new FighterPanelData(fighter, spawnedFighterPanel, SpawnedFightersPanels);
            FighterPanels.Add(spawnedFighgerPanelData);

            Image spawnedFighterImage = spawnedFighterPanel.transform.Find("Fighters").GetComponent<Image>();
            spawnedFighterImage.sprite = null;
            Sprite attackerSprite = fighter.GetArt().GetBody();
            if (attackerSprite != null)
            {
                spawnedFighterImage.sprite = attackerSprite;
            }
            else
            {
                Debug.LogError($"Error! Fighter {fighter.GetName()} has no body sprite in ConfigureFightWindowForAttackers!");
            }
        }

        HorizontalLayoutGroup attackersLayoutGroup = FightersContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthAttackers = FightersContainer.rect.width - attackersLayoutGroup.padding.left - attackersLayoutGroup.padding.right;
        float totalAttackerImageWidths = 0f;
        foreach (GameObject panel in SpawnedFightersPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalAttackerImageWidths += rectTransform.rect.width;
        }
        float attackerLayoutGroupSpacing = SpawnedFightersPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthAttackers - totalAttackerImageWidths) / (SpawnedFightersPanels.Count - 1))
            : 0f;

        attackersLayoutGroup.spacing = attackerLayoutGroupSpacing;

        List<Fighter> targets = moveEvent.GetTargets();
        DynamicText.text = Util.ListString(fighters) + " attack " + Util.ListString(targets) + "!";
    }

    public void ConfigureFightWindowForDefeatedFighter(Fighter target, string resultString, bool showFighterCollapse)
    {
        int targetTeam = target.GetTeam();
        TargetBackground.sprite = Fight.GetMapArt().GetBackground(targetTeam);
        
        RectTransform targetRectTransform = TargetFighterPanel.GetComponent<RectTransform>();
        targetRectTransform.anchoredPosition = new Vector2(0f, 0f);
        Image targetImage = TargetFighterPanel.transform.Find("Target").GetComponent<Image>();
        Sprite targetSprite = target.GetArt().GetBody();
        if (targetSprite != null)
        {
            targetImage.sprite = targetSprite;
        }
        else
        {
            Debug.LogError($"Error! Target fighter {target.GetName()} has no Body sprite!");
        }

        RectTransform targetDefeatedRectTransform = TargetDefeatedPanel.GetComponent<RectTransform>();
        targetDefeatedRectTransform.anchoredPosition = new Vector2(0f, 0f);
        Image targetDefeatedImage = TargetDefeatedPanel.transform.Find("TargetDefeated").GetComponent<Image>();
        Sprite targetDefeatedSprite = target.GetArt().GetDefeated();
        if (targetDefeatedSprite != null)
        {
            targetDefeatedImage.sprite = targetDefeatedSprite;
        }
        else
        {
            Debug.LogError($"Error! Target fighter {target.GetName()} has no Defeated sprite!");
        }

        if (showFighterCollapse)
        {
            TargetDefeatedPanel.gameObject.SetActive(false);
            TargetFighterPanel.gameObject.SetActive(true);
        }
        else
        {
            TargetDefeatedPanel.gameObject.SetActive(true);
            TargetFighterPanel.gameObject.SetActive(false);
        }
        FighterPanelData targetFighterPanelData = new FighterPanelData(target, TargetFighterPanel, null);
        FighterPanels.Add(targetFighterPanelData);

        TargetDefendersContainer.gameObject.SetActive(false);
        TargetDefendersContainer.anchoredPosition = new Vector2(0f, 0f);
        TargetDefendersMovementContainer.gameObject.SetActive(false);
        TargetDodge.gameObject.SetActive(false);
        TargetDeflect.gameObject.SetActive(false);
        
        List<Fighter> targetTeamList = Fight.GetTeamList(targetTeam);
        int targetTeamSize = targetTeamList.Count;
        float offsetPerFighter = 0f;
        if (targetTeamSize > 1)
        {
            offsetPerFighter = (TARGET_BACKGROUND_MAX_OFFSET - TARGET_X_ZERO_POINT) / (targetTeamSize - 1);
        }
        int fighterTeamIndex = targetTeamList.IndexOf(target);
        float offset = TARGET_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = TargetBackground.rectTransform.anchoredPosition;
        position.x = offset;
        TargetBackground.rectTransform.anchoredPosition = position;

        DynamicText.text = resultString;
    }

    public void ConfigureFightWindowForFighter(Fighter fighter)
    {
        int team = fighter.GetTeam();
        FighterBackground.sprite = Fight.GetMapArt().GetBackground(team);
        StatementTitle.color = Fight.GetTeamColor(team);

        List<Fighter> teamList = Fight.GetTeamList(team);
        int teamSize = teamList.Count;
        float offsetPerFighter = 0f;
        if (teamSize > 1)
        {
            offsetPerFighter = (FIGHTER_BACKGROUND_MAX_OFFSET - FIGHTER_X_ZERO_POINT) / (teamSize - 1);
        }
        int fighterTeamIndex = teamList.IndexOf(fighter);
        float offset = FIGHTER_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = FighterBackground.rectTransform.anchoredPosition;
        position.x = offset;
        FighterBackground.rectTransform.anchoredPosition = position;

        Image fighterImage = FighterFighterPanel.transform.Find("Fighter").GetComponent<Image>();
        fighterImage.sprite = null;
        Sprite fighterSprite = fighter.GetArt().GetBody();
        if (fighterSprite != null)
        {
            fighterImage.sprite = fighterSprite;
        }
        else
        {
            Debug.LogError($"Error! Fighter {fighter.GetName()} has no body sprite in ConfigureFightWindowForAttacker!");
        }
        FighterPanelData fighterPanelData = new FighterPanelData(fighter, FighterFighterPanel, null);
        FighterPanels.Add(fighterPanelData);
    }

    AnimationFrames ConfigureFightWindowForStatement(string statement, Fighter fighter, Enums.StatementType statementType)
    {
        int team = fighter.GetTeam();
        StatementBackground.sprite = Fight.GetMapArt().GetBackground(team);
        StatementTitle.color = Fight.GetTeamColor(team);

        FighterPanelData statementPanelData = new FighterPanelData(fighter, StatementFighterPanel, null);
        FighterPanels.Add(statementPanelData);

        List<Fighter> teamList = Fight.GetTeamList(team);
        int teamSize = teamList.Count;
        float offsetPerFighter = 0f;
        if (teamSize > 1)
        {
            offsetPerFighter = (STATEMENT_BACKGROUND_MAX_OFFSET - STATEMENT_FIGHTER_X_ZERO_POINT) / (teamSize - 1);
        }
        int fighterIndex = teamList.IndexOf(fighter);
        float backgroundOffset = STATEMENT_FIGHTER_X_ZERO_POINT + offsetPerFighter * fighterIndex;

        Vector2 backgroundPosition = StatementBackground.rectTransform.anchoredPosition;
        backgroundPosition.x = backgroundOffset;
        StatementBackground.rectTransform.anchoredPosition = backgroundPosition;

        StatementMotionBackground.gameObject.SetActive(statementType == Enums.StatementType.TooFast ? true : false);

        StatementFighter.sprite = null;
        AnimationFrames talkingFrames = fighter.GetArt().GetTalkingFrames();
        if (talkingFrames != null)
        {
            StatementFighter.sprite = talkingFrames.GetFrames()[0];
        }
        else
        {
            Debug.LogError($"Error! Fighter {fighter.GetName()} has no talking frames in ConfigureFightWindowForStatement!");
        }

        StatementTitle.text = $"{fighter.GetName()}:";
        StatementText.text = statement;

        return talkingFrames;
    }

    public void ConfigureFightWindowForSummons(MoveEvent moveEvent, List<Fighter> summonedFighters, bool removingSummons)
    {
        List<Fighter> fighters = moveEvent.GetFighters();
        int team = fighters[0].GetTeam();
        Move move = moveEvent.GetMoves()[0];
        bool isResurrection = moveEvent.CheckResurrection();

        FightersBackground.sprite = Fight.GetMapArt().GetBackground(team);
        RectTransform fightersBackgroundRectTransform = FightersBackgroundPanel.GetComponent<RectTransform>();
        fightersBackgroundRectTransform.anchoredPosition = new Vector2(0f, 0f);

        FightersDefeatedContainer.gameObject.SetActive(false);
        FightersDodge.gameObject.SetActive(false);
        FightersDeflect.gameObject.SetActive(false);
        FightersContainer.gameObject.SetActive(false);
        FightersContainer.anchoredPosition = new Vector2(0f, FIGHTERS_CONTAINER_DEFAULT_Y);

        SummonersContainer.gameObject.SetActive(true);
        SummonsContainer.gameObject.SetActive(removingSummons ? true : false);
        SummonAnimationsContainer.gameObject.SetActive(true);
        if (isResurrection && !removingSummons)
        {
            SummonsDefeatedContainer.gameObject.SetActive(true);
        }
        else
        {
            SummonsDefeatedContainer.gameObject.SetActive(false);
        }

        List<Fighter> teamList = Fight.GetTeamList(team);
        int teamSize = teamList.Count;
        float offsetPerFighter = 0f;
        if (teamSize > 1)
        {
            offsetPerFighter = (FIGHTERS_BACKGROUND_MAX_OFFSET - FIGHTERS_X_ZERO_POINT) / (teamSize - 1);
        }
        int fighterTeamIndex = teamList.IndexOf(fighters[0]);
        float offset = FIGHTERS_X_ZERO_POINT + offsetPerFighter * fighterTeamIndex;

        Vector2 position = FightersBackground.rectTransform.anchoredPosition;
        position.x = offset;
        FightersBackground.rectTransform.anchoredPosition = position;

        // Instantiate summoner panels
        for (int i = 0; i < fighters.Count; i++)
        {
            Fighter fighter = fighters[i];

            GameObject spawnedFighterPanel = Instantiate(
                FightersPrefab,
                SummonersContainer,
                false
            );

            SpawnedFightersPanels.Add(spawnedFighterPanel);
            FighterPanelData spawnedFightersPanelData = new FighterPanelData(fighter, spawnedFighterPanel, SpawnedFightersPanels);
            FighterPanels.Add(spawnedFightersPanelData);

            Image spawnedFighterImage = spawnedFighterPanel.transform.Find("Fighters").GetComponent<Image>();
            spawnedFighterImage.sprite = null;
            Sprite summonerSprite = removingSummons ? fighter.GetArt().GetDefeated() : fighter.GetArt().GetBody();
            if (summonerSprite != null)
            {
                spawnedFighterImage.sprite = summonerSprite;
            }
            else
            {
                Debug.LogError($"Error! Fighter {fighter.GetName()} has no body sprite in ConfigureFightWindowForSummons!");
            }
        }

        HorizontalLayoutGroup summonersLayoutGroup = SummonersContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthSummoners = SummonersContainer.rect.width - summonersLayoutGroup.padding.left - summonersLayoutGroup.padding.right;
        float totalSummonerPanelWidths = 0f;
        foreach (GameObject panel in SpawnedFightersPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalSummonerPanelWidths += rectTransform.rect.width;
        }
        float summonerLayoutGroupSpacing = SpawnedFightersPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthSummoners - totalSummonerPanelWidths) / (SpawnedFightersPanels.Count - 1))
            : 0f;

        summonersLayoutGroup.spacing = summonerLayoutGroupSpacing;

        // Instantiate summon panels
        for (int i = 0; i < summonedFighters.Count; i++)
        {
            Fighter summon = summonedFighters[i];

            GameObject spawnedSummonPanel = Instantiate(
                FightersPrefab,
                SummonsContainer,
                false
            );

            SpawnedSummonPanels.Add(spawnedSummonPanel);
            FighterPanelData spawnedSummonPanelData = new FighterPanelData(summon, spawnedSummonPanel, SpawnedSummonPanels);
            FighterPanels.Add(spawnedSummonPanelData);

            Image spawnedSummonImage = spawnedSummonPanel.transform.Find("Fighters").GetComponent<Image>();
            spawnedSummonImage.sprite = null;
            Sprite summonSprite = summon.GetArt().GetBody();
            if (summonSprite != null)
            {
                spawnedSummonImage.sprite = summonSprite;
            }
            else
            {
                Debug.LogError($"Error! Fighter {summon.GetName()} has no body sprite in ConfigureFightWindowForSummons!");
            }

            GameObject spawnedSummonDefeatedPanel = Instantiate(
                FightersPrefab,
                SummonsDefeatedContainer,
                false
            );

            SpawnedSummonDefeatedPanels.Add(spawnedSummonDefeatedPanel);

            Image spawnedSummonDefeatedImage = spawnedSummonDefeatedPanel.transform.Find("Fighters").GetComponent<Image>();
            spawnedSummonDefeatedImage.sprite = null;
            Sprite summonDefeatedSprite = summon.GetArt().GetDefeated();
            if (summonDefeatedSprite != null)
            {
                spawnedSummonDefeatedImage.sprite = summonDefeatedSprite;
            }
            else
            {
                Debug.LogError($"Error! Fighter {summon.GetName()} has no Defeated sprite in ConfigureFightWindowForSummons!");
            }
        }

        HorizontalLayoutGroup summonsLayoutGroup = SummonsContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthSummons = SummonsContainer.rect.width - summonsLayoutGroup.padding.left - summonsLayoutGroup.padding.right;
        float totalSummonPanelWidths = 0f;
        foreach (GameObject panel in SpawnedSummonPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalSummonPanelWidths += rectTransform.rect.width;
        }
        float summonLayoutGroupSpacing = SpawnedSummonPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthSummons - totalSummonPanelWidths) / (SpawnedSummonPanels.Count - 1))
            : 0f;

        summonsLayoutGroup.spacing = summonLayoutGroupSpacing;

        HorizontalLayoutGroup summonsDefeatedLayoutGroup = SummonsDefeatedContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthSummonsDefeated = SummonsDefeatedContainer.rect.width - summonsDefeatedLayoutGroup.padding.left - summonsDefeatedLayoutGroup.padding.right;
        float totalSummonDefeatedPanelWidths = 0f;
        foreach (GameObject panel in SpawnedSummonDefeatedPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalSummonDefeatedPanelWidths += rectTransform.rect.width;
        }
        float summonDefeatedLayoutGroupSpacing = SpawnedSummonDefeatedPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthSummonsDefeated - totalSummonDefeatedPanelWidths) / (SpawnedSummonDefeatedPanels.Count - 1))
            : 0f;

        summonsDefeatedLayoutGroup.spacing = summonDefeatedLayoutGroupSpacing;
    }

    public void ConfigureFightWindowForTeam(int team)
    {
        TeamBackground.sprite = Fight.GetMapArt().GetBackground(team);
        List<Fighter> fighters = Fight.GetTeamToDisplay(team);
        StatementTitle.color = Fight.GetTeamColor(team);

        TeamFightersContainer.anchoredPosition = new Vector2(0f, TEAM_FIGHTERS_CONTAINER_DEFAULT_Y);

        for (int i = 0; i < fighters.Count; i++)
        {
            Fighter fighter = fighters[i];

            GameObject spawnedFighterPanel = Instantiate(
                TeamFighterPrefab,
                TeamFightersContainer,
                false
            );

            SpawnedFightersPanels.Add(spawnedFighterPanel);
            FighterPanelData spawnedFighterPanelData = new FighterPanelData(fighter, spawnedFighterPanel, SpawnedFightersPanels);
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

        HorizontalLayoutGroup teamLayoutGroup = TeamFightersContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthTeam = TeamFightersContainer.rect.width - teamLayoutGroup.padding.left - teamLayoutGroup.padding.right;
        float totalTeamImageWidths = 0f;
        foreach (GameObject panel in SpawnedFightersPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();
            totalTeamImageWidths += rectTransform.rect.width;
        }
        float teamLayoutGroupSpacing = SpawnedFightersPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthTeam - totalTeamImageWidths) / (SpawnedFightersPanels.Count - 1))
            : 0f;

        teamLayoutGroup.spacing = teamLayoutGroupSpacing;
    }

    public IEnumerator DisplayAttackAgainstFightersTarget(MoveEvent moveEvent, Fighter target, string resultString, Hit hit)
    {
        HidePanels();
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(hit);
        ConfigureFightWindowForAttackAgainstTargets(moveEvent, hit);
        FightersPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(.5f);

        if (hit.CheckWasProtected() == true)
        {
            if (SpawnedDefenderMovementImages[0].rectTransform.localScale.x < 0)
            {
                FightersAnimator.Play("Fighters_Defenders_Left", 0, 0f);
            }
            else
            {
                FightersAnimator.Play("Fighters_Defenders_Right", 0, 0f);
            }
            yield return new WaitForSeconds(.3167f);
        }
        
        Enums.MoveType moveType = moveEvent.GetMoveType();
        if (moveType == Enums.MoveType.Melee || moveType == Enums.MoveType.NinTai)
        {
            int attackersLayer = FightersAnimator.GetLayerIndex("Attackers");
            FightersAnimator.Play("Attackers.Attackers_Melee", attackersLayer, 0f);
            yield return new WaitForSeconds(.2f);
        }

        Enums.HitResult hitResult = hit.GetResult();
        bool flightAvoided = hit.CheckFlightAvoided();
        Enums.TargetType targetType = moveEvent.GetTargetType();
        if(targetType == Enums.TargetType.EnemyTeam || targetType == Enums.TargetType.AllEnemies)
        {
            StartAttacks(moveEvent.GetMoves(), animationTimes.GetAttackDelays(), TeamAttacksContainer, TeamAttacksPrefab);
        }
        else
        {
            StartAttacks(moveEvent.GetMoves(), animationTimes.GetAttackDelays(), AttacksContainer, AttacksPrefab);
        }
        
        if (flightAvoided == false &&
            (hitResult == Enums.HitResult.Blocked || hitResult == Enums.HitResult.PartiallyBlocked
            || hitResult == Enums.HitResult.Avoided || hitResult == Enums.HitResult.PartiallyAvoided))
        {
            StartDefenses(hit.GetDefensiveMoves(), animationTimes.GetDefenseDelays(), DefensesContainer, DefensesPrefab);
        }
        else if (flightAvoided == true)
        {
            FightersAnimator.Play("Fighters_Flight", 0, 0f);
        }

        DynamicText.text = resultString;
        
        if (hitResult == Enums.HitResult.Miss || hitResult == Enums.HitResult.PartialHit)
        {
            if (FightersDodge.rectTransform.localScale.x < 0)
            {
                FightersAnimator.Play("Fighters_Dodge_Left", 0, 0f);
            }
            else
            {
                FightersAnimator.Play("Fighters_Dodge_Right", 0, 0f);
            }
        }

        bool playHitAnimation = false;
        if (moveEvent.CheckDoesDamage() == true && 
            (hitResult == Enums.HitResult.Hit || hitResult == Enums.HitResult.PartialHit
            || hitResult == Enums.HitResult.PartiallyAvoided || hitResult == Enums.HitResult.PartiallyBlocked
            || hitResult == Enums.HitResult.PartiallyDeflected || hitResult == Enums.HitResult.PartiallyAvoided))
        {
            playHitAnimation = true;
        }

        yield return new WaitForSeconds(animationTimes.GetImpactTime());
        if (playHitAnimation)
        {
            StartHit(FightersHit);
            
            if (target.CheckIfAlive() == true)
            {
                //FightersAnimator.Play("Fighters_Hit_Immediate", 0, 0f);
            }
        }
        if (hitResult == Enums.HitResult.Deflected || hitResult == Enums.HitResult.PartiallyDeflected)
        {
            if (hit.CheckWasProtected() == true)
            {
                FightersAnimator.Play("Fighters_Defenders_Deflect", 0, 0f);
            }
            else
            {
                FightersAnimator.Play("Fighters_Deflect", 0, 0f);
            }

            if (hitResult == Enums.HitResult.Deflected)
            {
                StopAttacks();
            }
        }
        // End the target's old status loops before starting any new trapping loops.
        List<Move> statusMoves = StopEndedStatusLoops(target, hitResult);

        // Stop attacks that trap the target and begin their loop animations.
        if (hitResult == Enums.HitResult.Hit || hitResult == Enums.HitResult.PartiallyDeflected ||
            hitResult == Enums.HitResult.PartiallyBlocked)
        {
            List<int> trappingMoveIndices = new List<int>();
            List<Move> moves = moveEvent.GetMoves();
            for (int i = 0; i < moves.Count; i++)
            {
                Move move = moves[i];
                if (move.CheckTrapsTarget() == true)
                {
                    trappingMoveIndices.Add(i);
                }
            }

            StopAttacks(trappingMoveIndices);
            FighterPanelData targetFighterPanelData = GetFighterPanelData(target);

            for (int i = 0; i < trappingMoveIndices.Count; i++)
            {
                int index = trappingMoveIndices[i];
                Move move = moves[index];
                StartFighterPanelBuff(target, move);
            }
        }

        if (statusMoves.Count > 0)
        {
            StartAttacks(statusMoves, null, AttacksContainer, AttacksPrefab, startFromHit: true, stopExistingAttacks: false);
        }

        yield return new WaitForSeconds(.15f);
        if (target.CheckIfAlive() == false)
        {
            FightersAnimator.Play("Fighters_Defeated", 0, 0f);
        }

        yield return new WaitUntil(() => (ActiveAttacks.Count == 0 && SpawnedDefenseImages.Count == 0));
        DefenseCoroutines.Clear();

        // Play successful hit animation
        if (playHitAnimation)
        {
            FightersAnimator.Play("Fighters_Hit", 0, 0f);
        }

        if (hitResult == Enums.HitResult.Deflected)
        {
            yield return new WaitForSeconds(1.5f);
        }
        else
        {
            yield return new WaitForSeconds(1f);
        }
    }

    public IEnumerator DisplayAttackAgainstTarget(MoveEvent moveEvent, Fighter target, string resultString, Hit hit)
    {
        HidePanels();
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(hit);
        ConfigureFightWindowForAttackAgainstTarget(moveEvent, hit, target);
        TargetPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(.5f);

        if (hit.CheckWasProtected() == true)
        {
            if (SpawnedDefenderMovementImages[0].rectTransform.localScale.x < 0)
            {
                TargetAnimator.Play("Target_Defenders_Left", 0, 0f);
            }
            else
            {
                TargetAnimator.Play("Target_Defenders_Right", 0, 0f);
            }
            yield return new WaitForSeconds(.3167f);
        }

        Enums.HitResult hitResult = hit.GetResult();
        bool flightAvoided = hit.CheckFlightAvoided();
        StartAttacks(moveEvent.GetMoves(), animationTimes.GetAttackDelays(), TargetAttacksContainer, TargetAttacksPrefab);

        // Play defensive animations unless the target avoided the attack with a flight move, in which case we skip the defensive animations and play the flight animation instead
        if (flightAvoided == false && 
            (hitResult == Enums.HitResult.Blocked || hitResult == Enums.HitResult.PartiallyBlocked
            || hitResult == Enums.HitResult.Avoided || hitResult == Enums.HitResult.PartiallyAvoided))
        {
            StartDefenses(hit.GetDefensiveMoves(), animationTimes.GetDefenseDelays(), TargetDefensesContainer, TargetDefensesPrefab);
        }
        else if (flightAvoided == true)
        {
            TargetAnimator.Play("Target_Flight", 0, 0f);
        }

        DynamicText.text = resultString;
        
        if (hitResult == Enums.HitResult.Miss || hitResult == Enums.HitResult.PartialHit)
        {
            if (TargetDodge.rectTransform.localScale.x < 0)
            {
                TargetAnimator.Play("Target_Dodge_Left", 0, 0f);
            }
            else
            {
                TargetAnimator.Play("Target_Dodge_Right", 0, 0f);
            }
        }

        bool playHitAnimation = false;
        if (hitResult == Enums.HitResult.Hit || hitResult == Enums.HitResult.PartialHit
        || hitResult == Enums.HitResult.PartiallyAvoided || hitResult == Enums.HitResult.PartiallyBlocked
        || hitResult == Enums.HitResult.PartiallyDeflected || hitResult == Enums.HitResult.PartiallyAvoided)
        {
            playHitAnimation = true;
        }

        yield return new WaitForSeconds(animationTimes.GetImpactTime());
        if (playHitAnimation)
        {
            StartHit(TargetHit);

            if (target.CheckIfAlive() == true)
            {
                //TargetAnimator.Play("Target_Hit_Immediate", 0, 0f);
            }
        }
        if (hitResult == Enums.HitResult.Deflected || hitResult == Enums.HitResult.PartiallyDeflected)
        {
            TargetAnimator.Play("Target_Deflect", 0, 0f);

            if (hitResult == Enums.HitResult.Deflected)
            {
                StopAttacks();
            }
        }
        // End the target's old status loops before starting any new trapping loops.
        List<Move> statusMoves = StopEndedStatusLoops(target, hitResult);

        // Stop attacks that trap the target and begin their loop animations.
        if (hitResult == Enums.HitResult.Hit || hitResult == Enums.HitResult.PartiallyDeflected ||
            hitResult == Enums.HitResult.PartiallyBlocked)
        {
            List<int> trappingMoveIndices = new List<int>();
            List<Move> moves = moveEvent.GetMoves();
            for (int i = 0; i < moves.Count; i++)
            {
                Move move = moves[i];
                if (move.CheckTrapsTarget() == true)
                {
                    trappingMoveIndices.Add(i);
                }
            }

            StopAttacks(trappingMoveIndices);
            FighterPanelData targetFighterPanelData = GetFighterPanelData(target);

            for (int i = 0; i < trappingMoveIndices.Count; i++)
            {
                int index = trappingMoveIndices[i];
                Move move = moves[index];
                StartFighterPanelBuff(target, move);
            }
        }

        if (statusMoves.Count > 0)
        {
            StartAttacks(statusMoves, null, TargetAttacksContainer, TargetAttacksPrefab, startFromHit: true, stopExistingAttacks: false);
        }

        yield return new WaitForSeconds(.15f);
        if (target.CheckIfAlive() == false)
        {
            TargetAnimator.Play("Target_Defeated", 0, 0f);
        }

        yield return new WaitUntil(() => (ActiveAttacks.Count == 0 && SpawnedDefenseImages.Count == 0));
        DefenseCoroutines.Clear();

        // Play successful hit animation
        if (playHitAnimation)
        {
            TargetAnimator.Play("Target_Hit", 0, 0f);
        }

        if (hitResult == Enums.HitResult.Deflected)
        {
            yield return new WaitForSeconds(1.5f);
        }
        else
        {
            yield return new WaitForSeconds(1f);
        }
    }

    public IEnumerator DisplayAttackAgainstTargets(MoveEvent moveEvent)
    {
        HidePanels();
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(null);
        ConfigureFightWindowForAttackAgainstTargets(moveEvent, null);
        FightersPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(.5f);
        
        Enums.MoveType moveType = moveEvent.GetMoveType();
        if (moveType == Enums.MoveType.Melee || moveType == Enums.MoveType.NinTai)
        {
            int attackersLayer = FightersAnimator.GetLayerIndex("Attackers");
            FightersAnimator.Play("Attackers.Attackers_Melee", attackersLayer, 0f);
            yield return new WaitForSeconds(.2f);
        }

        StartAttacks(moveEvent.GetMoves(), animationTimes.GetAttackDelays(), TeamAttacksContainer, TeamAttacksPrefab);

        yield return new WaitForSeconds(animationTimes.GetImpactTime());

        PauseAttacks();
        yield return new WaitForSeconds(.05f);

        StopAttacks();
        DefenseCoroutines.Clear();

        yield break;
    }

    public IEnumerator DisplayAttackerMovePreview(MoveEvent moveEvent)
    {
        HidePanels();
        ConfigureFightWindowForAttacker(0, moveEvent, true);
        FighterPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        string animation = GetFighterAnimation();
        FighterAnimator.Play(animation, 0, 0f);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(2f);
    }

    public IEnumerator DisplayAttackersMovePreview(MoveEvent moveEvent)
    {
        HidePanels();
        ConfigureFightWindowForAttackers(moveEvent);
        FightersPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        string attackersAnimation = GetFightersAnimation();
        FightersAnimator.Play(attackersAnimation, 0, 0f);
        StartFighterPanelStatuses();
            
        yield return new WaitForSeconds(1.5f);

        for (int i = 0; i < moveEvent.GetFighters().Count; i++)
        {
            HidePanels();
            ConfigureFightWindowForAttacker(i, moveEvent, false);
            FighterPanel.SetActive(true);
            DynamicTextPanel.SetActive(true);
            string animation = GetFighterAnimation();
            FighterAnimator.Play(animation, 0, 0f);
            StartFighterPanelStatuses();
            
            yield return new WaitForSeconds(2f);

        }
    }

    public IEnumerator DisplayBuffOnSelf(MoveEvent moveEvent, Fighter fighter)
    {
        HidePanels(true);
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(null);
        ConfigureFightWindowForAttackAgainstTarget(moveEvent, null, fighter);
        TargetPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(.5f);

        StartAttacks(moveEvent.GetMoves(), animationTimes.GetAttackDelays(), TargetDefensesContainer, TargetDefensesPrefab);
        //DynamicText.text = resultString;

        yield return new WaitForSeconds(animationTimes.GetImpactTime());
        
        StopAttacks();
        StartFighterPanelBuff(fighter, moveEvent.GetMoves()[0]);
        yield return new WaitForSeconds(1.5f);

        DefenseCoroutines.Clear();

        yield break;
    }

    public IEnumerator DisplayBuffOnTargets(MoveEvent moveEvent, string resultString)
    {
        HidePanels(true);
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(null);
        ConfigureFightWindowForAttackAgainstTargets(moveEvent, null);
        FightersPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(.5f);
        
        // We want to display one animation per target
        List<Move> moves = new List<Move>();
        List<float> delays = new List<float>();
        int numberOfTargets = moveEvent.GetTargets().Count;
        bool addToTargets = moveEvent.CheckAddToDisplayTargets();
        if (addToTargets == true)
        {
            numberOfTargets += 1;
        }
        for (int i = 0; i < numberOfTargets; i++)
        {
            moves.Add(moveEvent.GetMoves()[0]);
            delays.Add(0f);
        }
        StartMedicals(moves, delays, DefensesContainer, MedicalsPrefab, addToTargets);
        //DynamicText.text = resultString;

        //yield return new WaitUntil(() => SpawnedAttackerPanels.Count == 0);
        yield return new WaitForSeconds(animationTimes.GetImpactTime());
        StopMedicals();
        DefenseCoroutines.Clear();

        foreach (Fighter target in moveEvent.GetTargets())
        {
            StartFighterPanelBuff(target, moveEvent.GetMoves()[0]);
        }

        yield return new WaitForSeconds(1.5f);
    }

    public IEnumerator DisplayDefeatedFighter(Fighter fighter, string resultString, bool showFighterCollapse)
    {
        HidePanels();
        ConfigureFightWindowForDefeatedFighter(fighter, resultString, showFighterCollapse);
        TargetPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);        

        string animation = GetTargetAnimation();
        TargetAnimator.Play(animation, 0, 0f);
        yield return new WaitForSeconds(.25f);

        if (showFighterCollapse)
        {
            int defeatLayer = TargetAnimator.GetLayerIndex("Defeat");
            TargetAnimator.SetLayerWeight(defeatLayer, 1f);
            TargetAnimator.Play("Defeat.Target_Defeated", defeatLayer, 0f);
        }
        
        yield return new WaitForSeconds(1.75f);
    }

    public IEnumerator DisplayFightIntro()
    {
        yield return DisplayTeamIntro(1);
        yield return DisplayTeamIntro(2);
        if (Fight.GetTeams() == 3)
        {
            yield return DisplayTeamIntro(3);
        }
    }

    public IEnumerator DisplayFighterIntro(Fighter fighter)
    {
        HidePanels();
        ConfigureFightWindowForFighter(fighter);
        FighterPanel.SetActive(true);
        StatementTextPanel.SetActive(true);
        StartFighterPanelStatuses();
        StatementTitle.text = $"{fighter.GetName()}";
        StatementText.text = $"Overall Rating: {fighter.GetOverallRating():F1}";

        string animation = GetFighterAnimation();
        FighterAnimator.Play(animation, 0, 0f);
        yield return new WaitForSeconds(2f);

        List<string> statementTexts = new List<string>();
        List<Fighter> statementFighters = new List<Fighter>();
        Fight.GetStatement(statementTexts, statementFighters, Enums.StatementType.Attacking, fighter, true);
        yield return DisplayStatements(statementTexts, statementFighters, Enums.StatementType.Attacking);
        
        yield break;
    }

    public IEnumerator DisplayMedicalMoveOnSelf(MoveEvent moveEvent, string resultString)
    {
        HidePanels();
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(null);
        ConfigureFightWindowForAttackAgainstTarget(moveEvent, null, moveEvent.GetFighters()[0]);
        TargetPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(.5f);

        StartAttacks(moveEvent.GetMoves(), animationTimes.GetAttackDelays(), TargetDefensesContainer, TargetDefensesPrefab);
        DynamicText.text = resultString;

        yield return new WaitUntil(() => (ActiveAttacks.Count == 0 && SpawnedDefenseImages.Count == 0));
        DefenseCoroutines.Clear();

        yield return new WaitForSeconds(1.25f);
    }

    public IEnumerator DisplayMedicalMoveOnTargets(MoveEvent moveEvent, string resultString)
    {
        HidePanels();
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(null);
        ConfigureFightWindowForAttackAgainstTargets(moveEvent, null);
        FightersPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(.5f);
        
        // We want to display one animation per target
        List<Move> moves = new List<Move>();
        List<float> delays = new List<float>();
        int numberOfTargets = moveEvent.GetTargets().Count;
        bool medicalAddToTargets = moveEvent.CheckAddToDisplayTargets();
        if (medicalAddToTargets == true)
        {
            numberOfTargets += 1;
        }
        for (int i = 0; i < numberOfTargets; i++)
        {
            moves.Add(moveEvent.GetMoves()[0]);
            delays.Add(0f);
        }
        StartMedicals(moves, delays, FightersMedicalsContainer, MedicalsPrefab, medicalAddToTargets);
        DynamicText.text = resultString;

        yield return new WaitUntil(() => SpawnedAttackerPanels.Count == 0);
        MedicalCoroutines.Clear();
        DefenseCoroutines.Clear();

        yield return new WaitForSeconds(1.25f);
    }

    public IEnumerator DisplayMovePreview(MoveEvent moveEvent)
    {
        if (moveEvent.GetMoveType() == Enums.MoveType.Protect)
        {
            yield break;
        }
        
        int numberOfFighters = moveEvent.GetFighters().Count;
        if (numberOfFighters > 1)
        {
            yield return DisplayAttackersMovePreview(moveEvent);
        }
        else
        {
            yield return DisplayAttackerMovePreview(moveEvent);
        }
    }

    public IEnumerator DisplayStatement(string statement, Fighter fighter, Enums.StatementType statementType)
    {
        HidePanels();
        AnimationFrames talkingFrames = ConfigureFightWindowForStatement(statement, fighter, statementType);
        StatementPanel.SetActive(true);
        StatementTextPanel.SetActive(true);
        string animation = GetStatementAnimation();
        StatementAnimator.Play(animation, 0, 0f);
        StartTalking(talkingFrames.GetFrames());
        if (statementType == Enums.StatementType.TooFast)
        {
            AnimationFrames motionFrames = Fight.GetMapArt().GetMotionFrames();
            StartMotionStatement(motionFrames.GetFrames());
        }
        StartFighterPanelStatuses();

        yield return new WaitForSeconds(1.5f);
        StopTalking(talkingFrames.GetFrames());

        yield return new WaitForSeconds(1.5f);
        StopMotionStatement();
    }

    public IEnumerator DisplayStatements(List<string> statements, List<Fighter> fighters, Enums.StatementType statementType)
    {
        for (int i = 0; i < statements.Count; i++)
        {
            yield return DisplayStatement(statements[i], fighters[i], statementType);
        }

        yield break;
    }

    public IEnumerator DisplayStatusChange(MoveEvent moveEvent, Fighter fighter, string resultString, bool removeStatuses, List<Move> movesToRemove)
    {
        HidePanels();
        ConfigureFightWindowForAttackAgainstTarget(moveEvent, null, fighter);
        TargetPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();
        DynamicText.text = resultString;
        if (removeStatuses == true)
        {
            foreach (Move move in movesToRemove)
            {
                StartFighterPanelBuff(fighter, move);
            }
        }

        yield return new WaitForSeconds(.5f);

        if (removeStatuses == true)
        {
            List<float> delays = new List<float>();
            
            foreach (Move move in movesToRemove)
            {
                StopFighterPanelBuff(fighter, move);
                delays.Add(0f);
            }

            StartAttacks(movesToRemove, delays, TargetDefensesContainer, TargetDefensesPrefab, true);

            yield return new WaitUntil(() => (ActiveAttacks.Count == 0));

            yield return new WaitForSeconds(1.5f);
        }
        else
        {
            yield return new WaitForSeconds(2f);
        }

        yield break;
    }

    public IEnumerator DisplaySummoning(MoveEvent moveEvent, List<Fighter> summonedFighters, bool removingSummons = false)
    {
        HidePanels(removingSummons ? false : true);
        AnimationTimes animationTimes = moveEvent.GetAnimationTimes(null);
        ConfigureFightWindowForSummons(moveEvent, summonedFighters, removingSummons);
        FightersPanel.SetActive(true);
        DynamicTextPanel.SetActive(true);
        StartFighterPanelStatuses();
        if (removingSummons == true)
        {
            List<string> removedSummonsNames = new List<string>();
            foreach (Fighter summon in summonedFighters)
            {
                removedSummonsNames.Add(summon.GetName());
            }
            string displayString = Util.ListString(removedSummonsNames);
            if (removedSummonsNames.Count > 1)
            {
                displayString += " disappear!";
            }
            else
            {
                displayString += " disappears!";
            }
            DynamicText.text = displayString;
        }

        yield return new WaitForSeconds(.5f);
        
        // We want to display one animation per summon
        List<Move> moves = new List<Move>();
        List<float> delays = new List<float>();
        for (int i = 0; i < summonedFighters.Count; i++)
        {
            moves.Add(moveEvent.GetMoves()[0]);
            delays.Add(0f);
        }
        StartDefenses(moves, delays, SummonAnimationsContainer, DefensesPrefab);

        yield return new WaitForSeconds(animationTimes.GetImpactTime());
        if (moveEvent.CheckResurrection() == true)
        {
            SummonsDefeatedContainer.gameObject.SetActive(removingSummons ? true : false);
        }
        if (removingSummons == true)
        {
            SummonsContainer.gameObject.SetActive(false);
        }
        else
        {
            SummonsContainer.gameObject.SetActive(true);
        }

        yield return new WaitUntil(() => SpawnedDefenseImages.Count == 0);
        DefenseCoroutines.Clear();

        yield return new WaitForSeconds(.75f);
    }

    public IEnumerator DisplayTeamIntro(int team)
    {
        HidePanels();
        ConfigureFightWindowForTeam(team);
        TeamPanel.SetActive(true);
        StatementTextPanel.SetActive(true);
        StartFighterPanelStatuses();

        List<float> fighterOveralls = new List<float>();
        foreach (Fighter fighter in Fight.GetTeamList(team))
        {
            fighterOveralls.Add(fighter.GetOverallRating());
        }
        StatementTitle.text = $"Team {team}";
        StatementText.text = $"Overall Rating: {Fight.SumList(fighterOveralls):F1}";

        string animation = GetTeamAnimation();
        TeamAnimator.Play(animation, 0, 0f);
        yield return new WaitForSeconds(4f);

        foreach (Fighter fighter in Fight.GetTeamList(team))
        {
            yield return DisplayFighterIntro(fighter);
        }
        
        yield break;
    }

    public string GetFighterAnimation()
    {
        string animation = "";
        if (FighterAnimations.Count == 0)
        {
            return animation;
        }

        List<string> possibleAnimations = new List<string>();
        for (int i = 0; i < FighterAnimations.Count; i++)
        {
            if (i != PreviousFighterAnimation)
            {
                possibleAnimations.Add(FighterAnimations[i]);
            }
        }

        if (possibleAnimations.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleAnimations.Count);
            animation = possibleAnimations[index];
            PreviousFighterAnimation = FighterAnimations.IndexOf(animation);
            
            return animation;
        }

        return FighterAnimations[0];
    }

    public FighterPanelData GetFighterPanelData(Fighter fighter)
    {
        foreach (FighterPanelData fighterPanelData in FighterPanels)
        {
            if (fighterPanelData.GetFighter() == fighter)
            {
                return fighterPanelData;
            }
        }

        return null;
    }

    public string GetFightersAnimation()
    {
        string animation = "";
        if (FightersAnimations.Count == 0)
        {
            return animation;
        }

        List<string> possibleAnimations = new List<string>();
        for (int i = 0; i < FightersAnimations.Count; i++)
        {
            if (i != PreviousFightersAnimation)
            {
                possibleAnimations.Add(FightersAnimations[i]);
            }
        }

        if (possibleAnimations.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleAnimations.Count);
            animation = possibleAnimations[index];
            PreviousFightersAnimation = FightersAnimations.IndexOf(animation);
            
            return animation;
        }

        return FightersAnimations[0];
    }

    public string GetStatementAnimation()
    {
        string animation = "";
        if (StatementAnimations.Count == 0)
        {
            return animation;
        }

        List<string> possibleAnimations = new List<string>();
        for (int i = 0; i < StatementAnimations.Count; i++)
        {
            if (i != PreviousStatementAnimation)
            {
                possibleAnimations.Add(StatementAnimations[i]);
            }
        }

        if (possibleAnimations.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleAnimations.Count);
            animation = possibleAnimations[index];
            PreviousStatementAnimation = StatementAnimations.IndexOf(animation);
            
            return animation;
        }

        return StatementAnimations[0];
    }

    public string GetTargetAnimation()
    {
        string animation = "";
        if (TargetAnimations.Count == 0)
        {
            return animation;
        }

        List<string> possibleAnimations = new List<string>();
        for (int i = 0; i < TargetAnimations.Count; i++)
        {
            if (i != PreviousTargetAnimation)
            {
                possibleAnimations.Add(TargetAnimations[i]);
            }
        }

        if (possibleAnimations.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleAnimations.Count);
            animation = possibleAnimations[index];
            PreviousTargetAnimation = TargetAnimations.IndexOf(animation);
            
            return animation;
        }

        return TargetAnimations[0];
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

    public void HidePanels(bool keepDynamicText = false)
    {
        StopFighterPanelStatuses();

        // Release the collapse animation's visibility override for the next display.
        TargetAnimator.SetLayerWeight(TargetAnimator.GetLayerIndex("Defeat"), 0f);
        FighterPanel.SetActive(false);
        FightersPanel.SetActive(false);
        StatementPanel.SetActive(false);
        TargetPanel.SetActive(false);
        TeamPanel.SetActive(false);
        StatementTextPanel.SetActive(false);
        if (!keepDynamicText)
        {
            DynamicText.text = "";
            DynamicTextPanel.SetActive(false);
        }

        foreach (GameObject spawnedFighterPanel in SpawnedFightersPanels)
        {
            if (spawnedFighterPanel != null)
            {
                Destroy(spawnedFighterPanel.gameObject);
            }
        }
        SpawnedFightersPanels.Clear();

        foreach (GameObject spawnedFighterDefeatedPanel in SpawnedFightersDefeatedPanels)
        {
            if (spawnedFighterDefeatedPanel != null)
            {
                Destroy(spawnedFighterDefeatedPanel.gameObject);
            }
        }
        SpawnedFightersDefeatedPanels.Clear();

        foreach (GameObject spawnedAttackerPanel in SpawnedAttackerPanels)
        {
            if (spawnedAttackerPanel != null)
            {
                Destroy(spawnedAttackerPanel);
            }
        }
        SpawnedAttackerPanels.Clear();

        foreach (GameObject spawnedDefenderPanel in SpawnedDefenderPanels)
        {
            if (spawnedDefenderPanel != null)
            {
                Destroy(spawnedDefenderPanel);
            }
        }
        SpawnedDefenderPanels.Clear();

        foreach (GameObject spawnedDefenderDeflectPanel in SpawnedDefenderDeflectPanels)
        {
            if (spawnedDefenderDeflectPanel != null)
            {
                Destroy(spawnedDefenderDeflectPanel);
            }
        }
        SpawnedDefenderDeflectPanels.Clear();

        foreach (GameObject spawnedSummonPanel in SpawnedSummonPanels)
        {
            if (spawnedSummonPanel != null)
            {
                Destroy(spawnedSummonPanel);
            }
        }
        SpawnedSummonPanels.Clear();

        foreach (Image spawnedDefenderMovementImage in SpawnedDefenderMovementImages)
        {
            if (spawnedDefenderMovementImage != null)
            {
                Destroy(spawnedDefenderMovementImage.gameObject);
            }
        }
        SpawnedDefenderMovementImages.Clear();

        foreach (GameObject spawnedSummonDefeatedPanel in SpawnedSummonDefeatedPanels)
        {
            if (spawnedSummonDefeatedPanel != null)
            {
                Destroy(spawnedSummonDefeatedPanel);
            }
        }
        SpawnedSummonDefeatedPanels.Clear();

        FighterPanels.Clear();

        StopAttacks();
        StopDefenses();
    }

    private void OnDisable()
    {
        StopFighterPanelStatuses();
        Sprite[] emptySpriteArray = new Sprite[0];
        StopTalking(emptySpriteArray);
    }

    public void PauseAttacks()
    {
        AttacksPaused = true;
    }

    private IEnumerator PlayAttack(AttackAnimation attack, AnimationData animation, float delay, bool startFromHit = false)
    {
        Image image = attack.Image;
        // Hide the image during its delay, but keep its place in the layout.
        image.enabled = false;
        yield return WaitForAttack(delay);

        Sprite[] frames = animation.GetFrames();
        float frameDuration = 1f / animation.GetFramesPerSecond();

        int startIndex = startFromHit ? animation.GetImpactFrame() : 0;
        for (int i = startIndex; i < frames.Length; i++)
        {
            image.sprite = frames[i];
            image.enabled = true;
            // Trigger visual impact feedback here if appropriate.
            // if (i == animation.GetImpactFrame()) { ... }

            yield return WaitForAttack(frameDuration);
        }

        RemoveAttack(attack);
    }

    private IEnumerator PlayDefense(Image image, AnimationData animation, float delay)
    {
        // Hide the image during its delay, but keep its place in the layout.
        image.enabled = false;
        yield return WaitForAttack(delay);

        Sprite[] frames = animation.GetFrames();
        float frameDuration = 1f / animation.GetFramesPerSecond();

        for (int i = 0; i < frames.Length; i++)
        {
            image.sprite = frames[i];
            image.enabled = true;
            // Trigger visual impact feedback here if appropriate.
            // if (i == animation.GetImpactFrame()) { ... }

            yield return WaitForAttack(frameDuration);
        }

        SpawnedDefenseImages.Remove(image);
        //SpawnedTargetDefenseImages.Remove(image);
        Destroy(image.gameObject);
    }

    private IEnumerator PlayHit(Image image)
    {
        // Hide the image during its delay, but keep its place in the layout.
        image.enabled = false;

        Sprite[] frames = HitAnimationData.GetFrames();
        float frameDuration = 1f / HitAnimationData.GetFramesPerSecond();

        for (int i = 0; i < frames.Length; i++)
        {
            image.sprite = frames[i];
            image.enabled = true;
            // Trigger visual impact feedback here if appropriate.
            // if (i == animation.GetImpactFrame()) { ... }

            yield return WaitForAttack(frameDuration);
        }

        image.enabled = false;
    }

    private IEnumerator PlayMedical(GameObject panel, AnimationData animation, float delay, bool hideAnimation = false)
    {
        Image image = panel.transform.Find("MedicalMove").GetComponent<Image>();
        
        // Hide the image during its delay, but keep its place in the layout.
        image.enabled = false;
        yield return WaitForAttack(delay);

        Sprite[] frames = animation.GetFrames();
        float frameDuration = 1f / animation.GetFramesPerSecond();

        for (int i = 0; i < frames.Length; i++)
        {
            image.sprite = frames[i];
            // Some medical aniamtions may be hidden if the fighter was added to Targets
            image.enabled = !hideAnimation;
            // Trigger visual impact feedback here if appropriate.
            // if (i == animation.GetImpactFrame()) { ... }

            yield return WaitForAttack(frameDuration);
        }

        SpawnedAttackerPanels.Remove(panel);
        Destroy(panel);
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

    private void RemoveAttack(AttackAnimation attack)
    {
        ActiveAttacks.Remove(attack);
        if (attack.Image != null)
        {
            Destroy(attack.Image.gameObject);
        }
    }

    public void ResumeAttacks()
    {
        AttacksPaused = false;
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

        BuffAnimation buff = new BuffAnimation(fighterPanelData.GetFighter(), move, image);
        ActiveBuffs.Add(buff);
        buff.Coroutine = StartCoroutine(PlayStatus(image, animation));
    }

    public void StartAttacks(List<Move> moves, List<float> delays, RectTransform container, Image prefab, bool startFromHit = false, bool stopExistingAttacks = true)
    {
        if (stopExistingAttacks)
        {
            StopAttacks();
        }

        for (int i = 0; i < moves.Count; i++)
        {
            AnimationData animation = moves[i].GetAnimationData();

            if (animation == null ||
                animation.GetFrames() == null ||
                animation.GetFrames().Length == 0 ||
                animation.GetFramesPerSecond() <= 0f)
            {
                continue;
            }

            Image image = Instantiate(prefab, container, false);
            image.raycastTarget = false;

            float delay = delays != null && i < delays.Count ? Mathf.Max(0f, delays[i]) : 0f;
            AttackAnimation attack = new AttackAnimation(i, image);
            ActiveAttacks.Add(attack);
            attack.Coroutine = StartCoroutine(PlayAttack(attack, animation, delay, startFromHit));
        }

        HorizontalLayoutGroup attacksLayoutGroup = container.GetComponent<HorizontalLayoutGroup>();
        float availableWidthAttacks = container.rect.width - attacksLayoutGroup.padding.left - attacksLayoutGroup.padding.right;
        float totalAttackImageWidths = 0f;
        int containerAttackCount = 0;
        foreach (AttackAnimation attack in ActiveAttacks)
        {
            if (attack.Image.rectTransform.parent == container)
            {
                totalAttackImageWidths += attack.Image.rectTransform.rect.width;
                containerAttackCount++;
            }
        }
        float attacksLayoutGroupSpacing = containerAttackCount > 1
            ? Mathf.Min(0f, (availableWidthAttacks - totalAttackImageWidths) / (containerAttackCount - 1))
            : 0f;

        attacksLayoutGroup.spacing = attacksLayoutGroupSpacing;
    }

    public void StartDefenses(List<Move> moves, List<float> delays, RectTransform container, Image prefab)
    {
        StopDefenses();

        for (int i = 0; i < moves.Count; i++)
        {
            AnimationData animation = moves[i].GetAnimationData();

            if (animation == null ||
                animation.GetFrames() == null ||
                animation.GetFrames().Length == 0 ||
                animation.GetFramesPerSecond() <= 0f)
            {
                continue;
            }

            Image image = Instantiate(prefab, container, false);
            image.raycastTarget = false;
            SpawnedDefenseImages.Add(image);

            float delay = delays != null && i < delays.Count ? Mathf.Max(0f, delays[i]) : 0f;
            Coroutine coroutine = StartCoroutine(PlayDefense(image, animation, delay));
            DefenseCoroutines.Add(coroutine);
        }

        HorizontalLayoutGroup defensesLayoutGroup = container.GetComponent<HorizontalLayoutGroup>();
        float availableWidthDefenses = container.rect.width - defensesLayoutGroup.padding.left - defensesLayoutGroup.padding.right;
        float totalDefenseImageWidths = 0f;
        foreach (Image image in SpawnedDefenseImages)
        {
            totalDefenseImageWidths += image.rectTransform.rect.width;
        }
        float defensesLayoutGroupSpacing = SpawnedDefenseImages.Count > 1
            ? Mathf.Min(0f, (availableWidthDefenses - totalDefenseImageWidths) / (SpawnedDefenseImages.Count - 1))
            : 0f;

        defensesLayoutGroup.spacing = defensesLayoutGroupSpacing;
    }

    public void StartFighterPanelBuff(Fighter fighter, Move move)
    {
        foreach (FighterPanelData fighterPanelData in FighterPanels)
        {
            if (fighterPanelData.GetFighter() == fighter)
            {
                SpawnFighterPanelBuff(fighterPanelData, move);
            }
        }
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

    private void StartHit(Image image)
    {
        StopHit();
        HitCoroutine = StartCoroutine(PlayHit(image));
    }

    public void StartMedicals(List<Move> moves, List<float> delays, RectTransform container, GameObject prefab, bool addToTargetsForMedical)
    {
        StopMedicals();

        for (int i = 0; i < moves.Count; i++)
        {
            AnimationData animation = moves[i].GetAnimationData();

            if (animation == null ||
                animation.GetFrames() == null ||
                animation.GetFrames().Length == 0 ||
                animation.GetFramesPerSecond() <= 0f)
            {
                continue;
            }
                
            GameObject spawnedMedicalPanel = Instantiate(
                MedicalsPrefab,
                FightersMedicalsContainer,
                false
            );

            // We use SpawnedAttackerPanels because it has the right types and there are no attackers for medical moves
            SpawnedAttackerPanels.Add(spawnedMedicalPanel);

            Image spawnedMedicalImage = spawnedMedicalPanel.transform.Find("MedicalMove").GetComponent<Image>();

            if (addToTargetsForMedical && i == moves.Count - 1)
            {
                spawnedMedicalImage.enabled = false;
                //continue; // Don't animate the last medical move if that fighter was added to targets
            }

            spawnedMedicalImage.sprite = null;   
            spawnedMedicalImage.raycastTarget = false;

            float delay = delays != null && i < delays.Count ? Mathf.Max(0f, delays[i]) : 0f;
            bool hideAnimation = addToTargetsForMedical && i == moves.Count - 1;

            Coroutine coroutine = StartCoroutine(PlayMedical(spawnedMedicalPanel, animation, delay, hideAnimation));
            MedicalCoroutines.Add(coroutine);
        }

        HorizontalLayoutGroup medicalsLayoutGroup = container.GetComponent<HorizontalLayoutGroup>();
        float availableWidthMedicals = container.rect.width - medicalsLayoutGroup.padding.left - medicalsLayoutGroup.padding.right;
        float totalMedicalsPanelWidths = 0f;
        foreach (GameObject panel in SpawnedAttackerPanels)
        {
            RectTransform rectTransform = panel.GetComponent<RectTransform>();            
            totalMedicalsPanelWidths += rectTransform.rect.width;
        }
        float medicalsLayoutGroupSpacing = SpawnedAttackerPanels.Count > 1
            ? Mathf.Min(0f, (availableWidthMedicals - totalMedicalsPanelWidths) / (SpawnedAttackerPanels.Count - 1))
            : 0f;

        medicalsLayoutGroup.spacing = medicalsLayoutGroupSpacing;
    }

    private void StartMotionStatement(Sprite[] frames)
    {
        StopMotionStatement();

        if (frames == null || frames.Length == 0)
            return;

        MotionCoroutine = StartCoroutine(
            AnimateMotionStatement(frames)
        );
    }

    private void StartTalking(Sprite[] frames)
    {
        StopTalking(frames);

        if (frames == null || frames.Length == 0)
            return;

        TalkingCoroutine = StartCoroutine(
            AnimateTalking(frames)
        );
    }

    public void StartTargetAttacks(List<Move> moves, List<float> delays = null)
    {
        StartAttacks(moves, delays, TargetAttacksContainer, TargetAttacksPrefab);
    }

    public void StartTargetDefenses(List<Move> moves, List<float> delays = null)
    {
        StopDefenses();

        for (int i = 0; i < moves.Count; i++)
        {
            AnimationData animation = moves[i].GetAnimationData();

            if (animation == null ||
                animation.GetFrames() == null ||
                animation.GetFrames().Length == 0 ||
                animation.GetFramesPerSecond() <= 0f)
            {
                continue;
            }

            Image image = Instantiate(TargetDefensesPrefab, TargetDefensesContainer, false);
            image.raycastTarget = false;
            SpawnedDefenseImages.Add(image);

            float delay = delays != null && i < delays.Count ? Mathf.Max(0f, delays[i]) : 0f;
            Coroutine coroutine = StartCoroutine(PlayDefense(image, animation, delay));
            DefenseCoroutines.Add(coroutine);
        }

        HorizontalLayoutGroup defensesLayoutGroup = DefensesContainer.GetComponent<HorizontalLayoutGroup>();
        float availableWidthDefenses = DefensesContainer.rect.width - defensesLayoutGroup.padding.left - defensesLayoutGroup.padding.right;
        float totalDefenseImageWidths = 0f;
        foreach (Image image in SpawnedDefenseImages)
        {
            totalDefenseImageWidths += image.rectTransform.rect.width;
        }
        float defensesLayoutGroupSpacing = SpawnedDefenseImages.Count > 1
            ? Mathf.Min(0f, (availableWidthDefenses - totalDefenseImageWidths) / (SpawnedDefenseImages.Count - 1))
            : 0f;

        defensesLayoutGroup.spacing = defensesLayoutGroupSpacing;
    }

    public void StopAttacks()
    {
        for (int i = ActiveAttacks.Count - 1; i >= 0; i--)
        {
            StopAttack(ActiveAttacks[i]);
        }

        // Medical animations share the same display lifecycle, but own panels instead of attack images.
        foreach (Coroutine coroutine in MedicalCoroutines)
        {
            StopCoroutine(coroutine);
        }
        MedicalCoroutines.Clear();

        AttacksPaused = false;
    }

    public void StopAttacks(List<int> indicesToStop)
    {
        for (int i = ActiveAttacks.Count - 1; i >= 0; i--)
        {
            AttackAnimation attack = ActiveAttacks[i];
            if (indicesToStop.Contains(attack.MoveIndex))
            {
                StopAttack(attack);
            }
        }
    }

    private void StopAttack(AttackAnimation attack)
    {
        if (attack.Coroutine != null)
        {
            StopCoroutine(attack.Coroutine);
        }

        RemoveAttack(attack);
    }

    private void StopBuff(BuffAnimation buff)
    {
        if (buff.Coroutine != null)
        {
            StopCoroutine(buff.Coroutine);
        }

        if (buff.Image != null)
        {
            buff.Image.gameObject.SetActive(false);
            Destroy(buff.Image.gameObject);
        }

        ActiveBuffs.Remove(buff);
    }

    public void StopDefenses()
    {
        foreach (Coroutine coroutine in DefenseCoroutines)
        {
            StopCoroutine(coroutine);
        }

        DefenseCoroutines.Clear();

        foreach (Image image in SpawnedDefenseImages)
        {
            if (image != null)
                Destroy(image.gameObject);
        }
        SpawnedDefenseImages.Clear();
    }

    private List<Move> StopEndedStatusLoops(Fighter target, Enums.HitResult hitResult)
    {
        List<Move> statusMoves = new List<Move>();
        if (hitResult == Enums.HitResult.Hit || hitResult == Enums.HitResult.PartialHit ||
            hitResult == Enums.HitResult.PartiallyBlocked || hitResult == Enums.HitResult.PsychicSuccess ||
            hitResult == Enums.HitResult.PartiallyAvoided)
        {
            foreach (Status status in target.GetStatuses())
            {
                Enums.StatusType statusType = status.GetStatusType();
                if (statusType != Enums.StatusType.Trapped && statusType != Enums.StatusType.PsychicParalysis &&
                    statusType != Enums.StatusType.PsychicControl)
                {
                    continue;
                }

                if (hitResult == Enums.HitResult.PsychicSuccess && statusType == Enums.StatusType.Trapped)
                {
                    continue;
                }

                Move statusMove = status.GetMove();
                if (statusMove != null && statusMoves.Contains(statusMove) == false)
                {
                    StopFighterPanelBuff(target, statusMove);
                    statusMoves.Add(statusMove);
                }
            }
        }

        return statusMoves;
    }

    public void StopFighterPanelBuff(Fighter fighter, Move move)
    {
        for (int i = ActiveBuffs.Count - 1; i >= 0; i--)
        {
            BuffAnimation buff = ActiveBuffs[i];
            if (buff.Fighter == fighter && buff.Move == move)
            {
                StopBuff(buff);
            }
        }
    }

    private void StopHit()
    {
        if (HitCoroutine != null)
        {
            StopCoroutine(HitCoroutine);
            HitCoroutine = null;
            TargetHit.sprite = null;
            FightersHit.sprite = null;
        }
    }

    public void StopMedicals()
    {
        // Medical animations use the shared display lifecycle and attacker panel collection.
        StopAttacks();

        foreach (GameObject panel in SpawnedAttackerPanels)
        {
            if (panel != null)
            {
                panel.SetActive(false);
                Destroy(panel);
            }
        }
        SpawnedAttackerPanels.Clear();
    }

    private void StopMotionStatement()
    {
        if (MotionCoroutine != null)
        {
            StopCoroutine(MotionCoroutine);
            MotionCoroutine = null;
        }
    }

    public void StopFighterPanelStatuses()
    {
        for (int i = ActiveBuffs.Count - 1; i >= 0; i--)
        {
            StopBuff(ActiveBuffs[i]);
        }
    }

    private void StopTalking(Sprite[] frames)
    {
        if (TalkingCoroutine != null)
        {
            StopCoroutine(TalkingCoroutine);
            TalkingCoroutine = null;
            // First frame should be the resting frame.
            if (frames.Length > 0)
            {
                StatementFighter.sprite = frames[0];
            }
        }
    }

    private IEnumerator WaitForAttack(float seconds)
    {
        float remaining = seconds;

        while (remaining > 0f || AttacksPaused)
        {
            yield return null;

            if (!AttacksPaused)
            {
                remaining -= Time.deltaTime;
            }
        }
    }
}
