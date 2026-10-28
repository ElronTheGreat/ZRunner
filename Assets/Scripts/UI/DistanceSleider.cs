using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using TMPro;

public class DistanceSleider : MonoBehaviour
{
    //public UnityEngine.UIElements.Slider slider;
    public UnityEngine.UI.Slider slider;
    public TextMeshProUGUI valueText;
    public TextMeshProUGUI mainValueText;
    private float value;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        value = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        value = (float)slider.value;
        //slider.
        valueText.text = value.ToString();
    }
}
