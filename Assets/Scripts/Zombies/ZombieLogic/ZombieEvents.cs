using System;

public class ZombieEvents
{
    public event Action<Player> OnPlayerVisibilityChanged;
    public event Action OnAttack;
    public event Action OnDamageReceived;
    public event Action<float> OnHealthChanged;
    public event Action OnDied;


    public void RaiseOnPlayerVisibilityChanged(Player player)
        => OnPlayerVisibilityChanged?.Invoke(player);

    public void RaiseOnAttack()
        => OnAttack?.Invoke();

    public void RaiseOnDamageReceived()
        => OnDamageReceived?.Invoke();

    public void RaiseOnHealthChanged(float currentHealth)
        => OnHealthChanged?.Invoke(currentHealth);

    public void RaiseOnDied()
        => OnDied?.Invoke();
}
