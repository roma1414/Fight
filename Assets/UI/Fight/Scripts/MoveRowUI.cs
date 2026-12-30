using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MoveRowUI : MonoBehaviour, IPointerEnterHandler, IPointerMoveHandler, IPointerExitHandler
{
    private const float TooltipHoverDelay = 1f;

    [SerializeField] private Button button;
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text NameText;
    [SerializeField] private TMP_Text LevelText;
    [SerializeField] private TMP_Text ManaText;
    [SerializeField] private TMP_Text TargetText;
    [SerializeField] private TMP_Text TypeText;

    [SerializeField] private Color normalColor =
        new Color(0.15f, 0.15f, 0.15f, 1f);

    [SerializeField] private Color selectedColor =
        new Color(0.2f, 0.45f, 0.8f, 1f);

    public Move Move { get; private set; }
    public event Action<MoveRowUI, PointerEventData> Hovered;
    public event Action<MoveRowUI> HoverEnded;

    private Action<MoveRowUI> onSelected;
    private bool isHovered;
    private Coroutine hoverDelay;
    private PointerEventData hoverEventData;

    private void Awake()
    {
        button.onClick.AddListener(HandleClick);
    }

    public void Bind(Move move, Fighter fighter, Action<MoveRowUI> selectionCallback)
    {
        ClearHover();
        Move = move;
        onSelected = selectionCallback;
        Enums.MoveType moveType = move.GetMoveType();

        if (moveType == Enums.MoveType.Protect)
        {
            LevelText.text = "N/A";
        }
        else
        {
            LevelText.text = move.GetLevel().ToString();
        }

        NameText.text = move.GetName();
        ManaText.text = $"{100f * (float)move.GetMana() / (float)fighter.GetMaxMana():F0}";
        TargetText.text = move.GetTargetType().ToString();
        TypeText.text = move.GetMoveType().ToString();

        SetSelected(false);
    }

    private void ClearHover()
    {
        if (hoverDelay != null)
        {
            StopCoroutine(hoverDelay);
            hoverDelay = null;
        }

        hoverEventData = null;
        if (isHovered)
        {
            isHovered = false;
            HoverEnded?.Invoke(this);
        }
    }

    private void HandleClick()
    {
        onSelected?.Invoke(this);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(HandleClick);
    }

    private void OnDisable()
    {
        ClearHover();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        ClearHover();
        isHovered = true;
        hoverEventData = eventData;
        hoverDelay = StartCoroutine(NotifyHoverAfterDelay());
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ClearHover();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (isHovered)
        {
            hoverEventData = eventData;
            if (hoverDelay == null)
            {
                Hovered?.Invoke(this, eventData);
            }
        }
    }

    private IEnumerator NotifyHoverAfterDelay()
    {
        yield return new WaitForSecondsRealtime(TooltipHoverDelay);

        hoverDelay = null;
        if (isHovered)
        {
            Hovered?.Invoke(this, hoverEventData);
        }
    }

    public void SetSelected(bool selected)
    {
        background.color = selected ? selectedColor : normalColor;
    }
}
