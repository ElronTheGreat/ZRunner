using UnityEngine;

public class MeleeZombie : Zombie
{
    [SerializeField] private ZombieHealth health;
    [SerializeField] private ZombieMovement movement;
    [SerializeField] private ZombieVision vision;
    [SerializeField] private ZombieDetectionRange detectionRange;
    [SerializeField] private ZombieMeleeAttack meleeAttack;
    [SerializeField] private ZombieAnimator animator;

    protected override void AssembleComponents()
    {
        base.AssembleComponents();

        //Zombie Systems
        health.Initialize(state, events);
        vision.Initialize(events, detectionRange);
        meleeAttack.Initialize(state, events, health);
        movement.Initialize(state, events);
        animator.Initialize(state, events);
    }

    protected override ZombieState CreateState()
    {
        return base.CreateState();
    }

    protected override void HandleDeath()
    {
        base.HandleDeath();

        meleeAttack.enabled = false;
        movement.enabled = false;

        Destroy(this.gameObject, 1f);
    }
}
