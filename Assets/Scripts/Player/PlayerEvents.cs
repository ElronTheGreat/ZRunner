using System;
using UnityEngine;

public class PlayerEvents
{
    public event Action<int> OnLivesChanged;
    public event Action OnDied;
    public event Action OnInvulnerabilityGraceChange;

    public void RaiseOnLivesChanged(int currentLives) 
        => OnLivesChanged?.Invoke(currentLives);

    public void RaiseOnDied()
        => OnDied?.Invoke();

    public void RaiseOnInvulnerabilityGraceChange()
        => OnInvulnerabilityGraceChange?.Invoke();
}
