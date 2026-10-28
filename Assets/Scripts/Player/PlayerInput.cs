using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private MoveInput moveInput;
    //... other UI inputs

    public float moveIntent => moveInput ? moveInput.moveDir : 0f;
}
