using UnityEngine;

public class HealthScript : MonoBehaviour
{
    public GameObject[] heartsImage = new GameObject[3];
    private int countHearts;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AllHPRestored();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AllHPRestored()
    {
        heartsImage[0].SetActive(true);
        heartsImage[1].SetActive(true);
        heartsImage[2].SetActive(true);
        countHearts=2;
    }

    public void MinusOneHP()
    {
        heartsImage[countHearts].SetActive(false);
        countHearts--;
    }
}
