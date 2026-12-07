using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
public class Ingredient : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler

{
   
    private bool isDragging = false;
    public bool isMovable = true;
    private Vector2 offset;
    public bool inCookingStation;

    [System.Serializable]
    public struct OnClickEvents
    {
        public UnityEvent onMouseDown;
        public UnityEvent onMouseRelease;
    }
    [Header("Events")]
    public OnClickEvents onClickEvents;
    public void OnDrag(PointerEventData eventData)
    {
        if (!isMovable) return;
        transform.position = eventData.position - offset;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isMovable) return;
        offset = eventData.position - new Vector2(transform.position.x, transform.position.y);
        isDragging = true;
        transform.SetAsLastSibling();
        onClickEvents.onMouseDown?.Invoke();
        if (gameObject.GetComponent<RawImage>() != null)
        {
            gameObject.GetComponent<RawImage>().raycastTarget = false;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isDragging)
        {
            if (!isMovable) return;
            isDragging = false;
            onClickEvents.onMouseRelease?.Invoke();

            gameObject.GetComponent<RawImage>().raycastTarget = true;
            if (inCookingStation) Destroy(gameObject);
        }
    }
}

