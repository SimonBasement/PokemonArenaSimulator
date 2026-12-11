using UnityEngine;
using UnityEngine.EventSystems;

public class ClickableFighter : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        FindAnyObjectByType<TurnExecute>().GetTarget(GetComponent<FighterAttributes>());
    }
}
