using UnityEngine;
using UnityEngine.EventSystems;

public abstract class TooltipTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [SerializeField] private Tooltip _tooltip;

    protected abstract string GetText(); // each trigger decides what the tooltip says

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Hover " + name);
        string text = GetText();
        if (!string.IsNullOrEmpty(text)) _tooltip.Show(text, eventData.position);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        _tooltip.Move(eventData.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _tooltip.Hide();
    }
}
