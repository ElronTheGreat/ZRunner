using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text deathText;

    private PlayerEvents events;
    private int maxLives;

    public void Initialize(PlayerEvents events, int maxLives)
    {
        this.events = events;
        this.maxLives = maxLives;
        this.events.OnLivesChanged += OnLivesChanged;
        this.events.OnDied += OnDied;

        healthText.text = this.maxLives.ToString();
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

        healthText.text = lives.ToString();
    }

    void OnDied()
    {
        deathText.gameObject.SetActive(true);
    }
}