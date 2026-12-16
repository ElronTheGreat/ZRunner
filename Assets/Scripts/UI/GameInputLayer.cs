using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameInputLayer : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public float moveDir = 0; // -1 ... 1
    public event Action<Vector2> OnTap;

    [SerializeField] private float maxSpeedDragDist;
    [SerializeField] private GameObject visualPointer;
    [SerializeField] private float timeBeforeTapCancel = 0.3f;

    private Vector2 dragBeginPoint;
    private float currentTapPressTime;

    public void OnPointerDown(PointerEventData eventData)
    {
        dragBeginPoint = eventData.position;
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, eventData.position, Camera.main, out Vector2 pointerPos);
        visualPointer.transform.localPosition = pointerPos;

        currentTapPressTime = timeBeforeTapCancel;
    }

    public void OnDrag(PointerEventData eventData)
    {
        visualPointer.SetActive(true);
        float dist = dragBeginPoint.x - eventData.position.x;
        float dragStrength = Mathf.InverseLerp(0f, maxSpeedDragDist, Mathf.Abs(dist));
        moveDir = dist < 0 ? dragStrength : -dragStrength;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        dragBeginPoint = Vector2.zero;
        moveDir = 0f;
        visualPointer.SetActive(false);

        if (currentTapPressTime > 0)
        {
            Debug.Log("tap");
            OnTap?.Invoke(eventData.position);
        }
    }

    void Update() => currentTapPressTime -= Time.deltaTime;
}
