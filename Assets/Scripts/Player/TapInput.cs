using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TapInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public event Action<Vector2> OnTap;
    [SerializeField] private float timeBeforeTapCancel = 0.3f;

    private float currentTapPressTime;

    public void OnPointerDown(PointerEventData eventData)
    {
        currentTapPressTime = timeBeforeTapCancel;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (currentTapPressTime > 0)
            OnTap?.Invoke(Input.mousePosition);
    }
    
    void Update() => currentTapPressTime -= Time.deltaTime;
}
