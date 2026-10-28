using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [Header("References")]
    public RectTransform joystickBG;
    public RectTransform joystickHandle;

    [Header("Output")]
    public Vector2 joystickVector;

    private Vector2 startPosition;
    private float radius;

    private void Start()
    {
        startPosition = joystickBG.anchoredPosition;

        radius = joystickBG.sizeDelta.x * 0.5f;

        joystickBG.gameObject.SetActive(false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        joystickBG.gameObject.SetActive(true);

        Vector2 pos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            (RectTransform)transform.parent,
            eventData.position,
            eventData.pressEventCamera,
            out pos
        );

        joystickBG.anchoredPosition = pos;
        joystickHandle.anchoredPosition = Vector2.zero;

        OnDrag(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 currentPos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBG,
            eventData.position,
            eventData.pressEventCamera,
            out currentPos
        );

        joystickVector = Vector2.ClampMagnitude(
            currentPos / radius,
            1f
        );

        joystickHandle.anchoredPosition =
            joystickVector * radius;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        joystickVector = Vector2.zero;

        joystickHandle.anchoredPosition =
            Vector2.zero;

        joystickBG.gameObject.SetActive(false);
    }

    public float Horizontal
    {
        get { return joystickVector.x; }
    }

    /*public float Vertical
    {
        get { return joystickVector.y; }
    }*/
}