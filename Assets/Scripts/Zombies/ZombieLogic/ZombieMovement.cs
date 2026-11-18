using UnityEngine;

public class ZombieMovement : MonoBehaviour
{
    private ZombieState state;
    private ZombieEvents events;
    private Player detectedTarget;

    private void Awake() => enabled = false;

    public void Initialize(ZombieState zombieState, ZombieEvents zombieEvents)
    {
        state = zombieState;
        events = zombieEvents;

        events.OnPlayerVisibilityChanged += TargetDetectionChanged;

        enabled = true;
    }

    void Update()
    {
        if (detectedTarget != null)
            Move(detectedTarget.transform);
        else
            state.currentMoveSpeed = 0f; // -> rb.velocity
    }

    private void Move(Transform movementTarget)
    {
        Vector2 dirToTarget = movementTarget.position - transform.position;
        float currentMoveSpeed = state.movementSpeed;
        transform.Translate(dirToTarget.normalized * currentMoveSpeed * Time.deltaTime, Space.World);
        state.currentMoveSpeed = 1f; // -> rb.velocity
    }

    private void TargetDetectionChanged(Player player) 
        => detectedTarget = player;

    private void OnDestroy()
    {
        if (events != null)
            events.OnPlayerVisibilityChanged -= TargetDetectionChanged;
    }
}
