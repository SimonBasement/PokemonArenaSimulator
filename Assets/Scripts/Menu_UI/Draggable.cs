using UnityEngine;
using UnityEngine.EventSystems;

public class Draggable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 _home;

    public void OnBeginDrag(PointerEventData eventData)
    {
        _home = transform.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = MouseWorld(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        foreach (Collider2D hit in Physics2D.OverlapPointAll(MouseWorld(eventData)))
        {
            if (hit.TryGetComponent(out IDropTarget target))
            {
                target.Receive(gameObject);
                break;
            }
        }

        transform.position = _home; // always go back, so the possible fighters stay
    }

    private Vector3 MouseWorld(PointerEventData eventData)
    {
        Vector3 world = Camera.main.ScreenToWorldPoint(eventData.position);
        world.z = _home.z;
        return world;
    }
}
