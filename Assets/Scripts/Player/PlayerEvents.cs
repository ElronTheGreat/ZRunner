using System;
using UnityEngine;

public class PlayerEvents
{
    public event Action<int> OnLivesChanged;
    public event Action OnDied;
    public event Action OnInvulnerabilityGraceChange;
    public event Action<WeaponState> OnWeaponPickUp;
    public event Action<WeaponState, int> OnAmmoChanged;

    public void RaiseOnLivesChanged(int currentLives) 
        => OnLivesChanged?.Invoke(currentLives);

    public void RaiseOnDied()
        => OnDied?.Invoke();

    public void RaiseOnInvulnerabilityGraceChange()
        => OnInvulnerabilityGraceChange?.Invoke();

    public void RaiseOnWeaponPickUp(WeaponState weapon)
        => OnWeaponPickUp?.Invoke(weapon);

    public void RaiseOnAmmoChanged(WeaponState weapon, int currentAmmo)
        => OnAmmoChanged?.Invoke(weapon, currentAmmo);
}
