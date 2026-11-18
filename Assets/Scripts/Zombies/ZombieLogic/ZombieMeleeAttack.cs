using UnityEditor.PackageManager;
using UnityEngine;

public class ZombieMeleeAttack : MonoBehaviour
{
    private ZombieState state;
    private ZombieEvents events;

    private ZombieHealth t;

    private void Awake() => enabled = false;

    public void Initialize(ZombieState zombieState, ZombieEvents zombieEvents, ZombieHealth test)
    {
        state = zombieState;
        events = zombieEvents;

        enabled = true;

        t = test;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(state.isDead) return;

        if (collision.gameObject.TryGetComponent<PlayerHealth>(out PlayerHealth playerHealth))
        {
            playerHealth.TakeDamage(this);
            events.RaiseOnAttack();

            //
            t.ReceiveDamage(15f, Vector2.zero, 0f);
        }
    }
}
