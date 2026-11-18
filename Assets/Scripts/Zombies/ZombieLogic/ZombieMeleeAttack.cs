using UnityEditor.PackageManager;
using UnityEngine;

public class ZombieMeleeAttack : MonoBehaviour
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

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(state.isDead) return;

        if (collision.gameObject.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
        {
            playerHealth.TakeDamage(this);
            events.RaiseOnAttack();
        }
    }
}
