using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MoveDescriptionTooltip : MonoBehaviour
{
    private const float Padding = 12f;
    private const float MaximumWidth = 420f;
    private const float CanvasMargin = 8f;
    private const float PointerOffset = 18f;

    private Canvas RootCanvas;
    private RectTransform CanvasRect;
    private RectTransform TooltipRect;
    private TextMeshProUGUI DescriptionText;
    private string Description;
    private string MoveName;
    private Vector2 AvailableSize;

    public static MoveDescriptionTooltip Create(Canvas canvas, TMP_FontAsset font)
    {
        if (canvas == null)
        {
            return null;
        }

        Canvas rootCanvas = canvas.rootCanvas;
        GameObject tooltipObject = new GameObject("MoveDescriptionTooltip",
            typeof(RectTransform), typeof(Image), typeof(MoveDescriptionTooltip));
        tooltipObject.layer = rootCanvas.gameObject.layer;
        tooltipObject.transform.SetParent(rootCanvas.transform, false);

        MoveDescriptionTooltip tooltip = tooltipObject.GetComponent<MoveDescriptionTooltip>();
        tooltip.RootCanvas = rootCanvas;
        tooltip.CanvasRect = rootCanvas.GetComponent<RectTransform>();
        tooltip.TooltipRect = tooltipObject.GetComponent<RectTransform>();
        tooltip.TooltipRect.anchorMin = tooltip.CanvasRect.pivot;
        tooltip.TooltipRect.anchorMax = tooltip.CanvasRect.pivot;
        tooltip.TooltipRect.pivot = new Vector2(0f, 1f);

        Image background = tooltipObject.GetComponent<Image>();
        background.color = Color.black;
        background.raycastTarget = false;

        GameObject textObject = new GameObject("Description", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.layer = tooltipObject.layer;
        textObject.transform.SetParent(tooltipObject.transform, false);
        tooltip.DescriptionText = textObject.GetComponent<TextMeshProUGUI>();
        tooltip.DescriptionText.font = font != null ? font : TMP_Settings.defaultFontAsset;
        tooltip.DescriptionText.fontSize = 28f;
        tooltip.DescriptionText.color = new Color32(0xE6, 0xE6, 0xE6, 0xFF);
        tooltip.DescriptionText.alignment = TextAlignmentOptions.TopLeft;
        tooltip.DescriptionText.textWrappingMode = TextWrappingModes.Normal;
        tooltip.DescriptionText.overflowMode = TextOverflowModes.Ellipsis;
        tooltip.DescriptionText.raycastTarget = false;

        RectTransform textRect = tooltip.DescriptionText.rectTransform;
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.one * Padding;
        textRect.offsetMax = Vector2.one * -Padding;

        tooltip.Hide();
        return tooltip;
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show(string moveName, string description, Vector2 screenPosition, Camera eventCamera)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            Hide();
            return;
        }

        Rect bounds = CanvasRect.rect;
        Vector2 availableSize = new Vector2(
            Mathf.Max(1f, Mathf.Min(MaximumWidth, bounds.width - CanvasMargin * 2f)),
            Mathf.Max(1f, bounds.height - CanvasMargin * 2f));

        if (MoveName != moveName || Description != description || AvailableSize != availableSize)
        {
            MoveName = moveName;
            Description = description;
            AvailableSize = availableSize;
            string text = $"<b>{moveName}</b>\n\n{description}";
            DescriptionText.text = text;
            float textWidth = Mathf.Max(1f, availableSize.x - Padding * 2f);
            Vector2 preferredSize = DescriptionText.GetPreferredValues(text, textWidth, Mathf.Infinity);
            TooltipRect.sizeDelta = new Vector2(
                Mathf.Min(availableSize.x, preferredSize.x + Padding * 2f),
                Mathf.Min(availableSize.y, preferredSize.y + Padding * 2f));
        }

        Camera camera = RootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null : (eventCamera != null ? eventCamera : RootCanvas.worldCamera);
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            CanvasRect, screenPosition, camera, out Vector2 pointer))
        {
            Hide();
            return;
        }

        Vector2 size = TooltipRect.sizeDelta;
        float left = bounds.xMin + CanvasMargin;
        float right = bounds.xMax - CanvasMargin;
        float bottom = bounds.yMin + CanvasMargin;
        float top = bounds.yMax - CanvasMargin;
        float x = pointer.x + PointerOffset;
        float y = pointer.y - PointerOffset;

        if (x + size.x > right)
        {
            x = pointer.x - PointerOffset - size.x;
        }
        if (y - size.y < bottom)
        {
            y = pointer.y + PointerOffset + size.y;
        }

        TooltipRect.anchoredPosition = new Vector2(
            Mathf.Clamp(x, left, Mathf.Max(left, right - size.x)),
            Mathf.Clamp(y, Mathf.Min(top, bottom + size.y), top));
        TooltipRect.SetAsLastSibling();
        gameObject.SetActive(true);
    }
}
