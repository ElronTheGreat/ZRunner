using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Vector2 movingBoundries = new Vector2(-3f, 3f);
    private PlayerInput input;
    private PlayerState state;

    public void Initialize(PlayerInput inputSystem, PlayerState playerState)
    {
        input = inputSystem;
        state = playerState;
    }

    private void Update()
    {
        float currentMoveSpeed = input.moveIntent * state.movementSpeed;
        transform.Translate(new Vector2(currentMoveSpeed * Time.deltaTime, 0f), Space.World);
        float clampedX = Mathf.Clamp(transform.position.x, movingBoundries.x, movingBoundries.y);
        transform.position = new(clampedX, transform.position.y);
        state.currentMoveSpeed = Mathf.Abs(currentMoveSpeed);
    }
}
