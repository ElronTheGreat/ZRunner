using UnityEngine;

public abstract class Zombie : MonoBehaviour
{
    protected ZombieState state;
    protected ZombieEvents events;
    protected ZombieContext _ctx;
    protected Transform playerTransform;

    protected void Start() => AssembleComponents();

    public void Initialize(ZombieContext ctx) => _ctx = ctx;

    protected virtual void AssembleComponents()
    {
        if (_ctx == null)
        {
            Debug.LogError("Zombie was not initialized");
            return;
        }

        state = CreateState();

        events = new ZombieEvents();

        events.OnDied += HandleDeath;
    }

    protected virtual ZombieState CreateState()
    {
        var p = _ctx.zombieParams;
        playerTransform = _ctx.playerTransform;
        
        return new ZombieState
        {
            health = p.health,
            movementSpeed = p.speed,
            //...
        };
    }

    protected virtual void HandleDeath()
    {
        //global zombie death handling
    }
}