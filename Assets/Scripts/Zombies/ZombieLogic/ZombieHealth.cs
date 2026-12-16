using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    private ZombieState state;
    private ZombieEvents events;

    private void Awake() => enabled = false;

    public void Initialize(ZombieState zombieState, ZombieEvents zombieEvents)
    {
        state = zombieState;
        events = zombieEvents;

        enabled = true;
    }

    public void ReceiveDamage(float damage, Vector2 dir, float force)
    {
        state.health = Mathf.Clamp(state.health - damage, 0f, Mathf.Infinity);
        events.RaiseOnDamageReceived();
        events.RaiseOnHealthChanged(state.health);
        //dir & force will be applied to knockback

        if (state.health <= 0)
            Die();
    }

    private void Die()
    {
        state.isDead = true;
        events.RaiseOnDied();
    }

    public bool IsDead() => state.isDead;
}
