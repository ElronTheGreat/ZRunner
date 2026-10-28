using TMPro;
using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text deathText;

    private PlayerEvents _events;
    private int _maxLives;

    public void Initialize(PlayerEvents events, int maxLives)
    {
        _events = events;
        _maxLives = maxLives;
        _events.OnLivesChanged += OnLivesChanged;
        _events.OnDied += OnDied;

        healthText.text = _maxLives.ToString();
    }

    void OnDestroy()
    {
        if (_events == null) return;
        _events.OnLivesChanged -= OnLivesChanged;
        _events.OnDied -= OnDied;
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