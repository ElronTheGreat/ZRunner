using UnityEngine;
using UnityEngine.EventSystems;

public class MoveInput : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public float moveDir = 0; // -1 ... 1
    [SerializeField] private float maxSpeedDragDist;
    [SerializeField] private GameObject visualPointer;

    private Vector2 dragBeginPoint;

    public void OnPointerDown(PointerEventData eventData)
    {
        dragBeginPoint = eventData.position;
        visualPointer.SetActive(true);
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, eventData.position, Camera.main, out Vector2 pointerPos);
        visualPointer.transform.localPosition = pointerPos;
    }

    public void OnDrag(PointerEventData eventData)
    {
        float dist = dragBeginPoint.x - eventData.position.x;
        float dragStrength = Mathf.InverseLerp(0f, maxSpeedDragDist, Mathf.Abs(dist));
        moveDir = dist < 0 ? dragStrength : -dragStrength;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragBeginPoint = Vector2.zero;
        moveDir = 0f;
        visualPointer.SetActive(false);
    }
}
