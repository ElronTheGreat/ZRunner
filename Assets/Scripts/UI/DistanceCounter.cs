using TMPro;
using UnityEngine;

public class DistanceCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text distanceText;

    private float count;

    private void Update() => count += Time.deltaTime;

    private void FixedUpdate() 
        => distanceText.SetText("{0:0.0}", Mathf.Floor(count * 10f * 2f) / 10f);
}
