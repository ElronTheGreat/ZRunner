using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Initial Player Stats")]
    [SerializeField] private int initialHealth;
    [SerializeField] private int initialMovementSpeed;
    [SerializeField] private float initialInvisibilityGraceTime;

    [Header("Player Systems")]
    public PlayerHealth health;
    [SerializeField] private PlayerInput input;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private PlayerAnimator animator;
    public WeaponHandler weaponHandler;
    [SerializeField] private PlayerPickupCollector collector;
    [SerializeField] private HealthUI healthUI;
    [SerializeField] private WeaponUI weaponUI;

    private PlayerState state;
    private PlayerEvents events;

    private void Start()
    {
        state = new PlayerState
        {
            health = initialHealth,
            maxHealth = initialHealth,
            movementSpeed = initialMovementSpeed,
            isDead = false,
            invulnerabilityGraceTime = initialInvisibilityGraceTime
        };

        events = new PlayerEvents();

        //Player Systems
        movement.Initialize(input, state);
        weaponHandler.Initialize(input, state, events);
        health.Initialize(state, events);
        animator.Initialize(state, events);
        collector.Initialize(this);

        //UI
        healthUI.Initialize(events, state.health);
        weaponUI.Initialize(events);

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
