using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Initial Player Stats")]
    [SerializeField] private int initialHealth;
    [SerializeField] private int initialMovementSpeed;
    [SerializeField] private float initialInvisibilityGraceTime;

    [Header("Player Systems")]
    [SerializeField] private PlayerHealth health;
    [SerializeField] private PlayerInput input;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerAnimator animator;
    [SerializeField] private WeaponHandler weaponHandler;
    [SerializeField] private HealthUI healthUI;

    private PlayerState state;
    private PlayerEvents events;

    private void Start()
    {
        state = new PlayerState
        {
            health = initialHealth,
            movementSpeed = initialMovementSpeed,
            isDead = false,
            invulnerabilityGraceTime = initialInvisibilityGraceTime
        };

        events = new PlayerEvents();

        //Player Systems
        movement.Initialize(input, state);
        health.Initialize(state, events);
        animator.Initialize(state, events);

        //UI
        healthUI.Initialize(events, state.health);

        events.OnDied += HandleDeath;
    }

    private void HandleDeath()
    {
        movement.enabled = false;
        weaponHandler.enabled = false;
        input.enabled = false;
        healthUI.enabled = false;
    }
}
