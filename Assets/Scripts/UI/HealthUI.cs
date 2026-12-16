using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private GameObject heartsParent;
    [SerializeField] private GameObject heartPrefab;
    [SerializeField] private TMP_Text deathText;

    private PlayerEvents events;
    private int maxLives;

    public void Initialize(PlayerEvents events, int maxLives)
    {
        this.events = events;
        this.maxLives = maxLives;
        this.events.OnLivesChanged += OnLivesChanged;
        this.events.OnDied += OnDied;

        RenderHearts(this.maxLives);
    }

    void OnDestroy()
    {
        if (events == null) return;
        events.OnLivesChanged -= OnLivesChanged;
        events.OnDied -= OnDied;
    }

    void OnLivesChanged(int lives)
    {
        if(lives < 0)
            lives = 0;

        RenderHearts(lives);
    }

    void OnDied()
    {
        deathText.gameObject.SetActive(true);
    }

    private void RenderHearts(int count)
    {
        for (int i = heartsParent.transform.childCount - 1; i >= 0; i--)
            Object.Destroy(heartsParent.transform.GetChild(i).gameObject);

        for (int i = 0; i < count; i++)
            Instantiate(heartPrefab, heartsParent.transform);
    }
}