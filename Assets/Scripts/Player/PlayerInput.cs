using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private GameInputLayer gameInput;
    //... other UI inputs

    public float moveIntent => gameInput ? gameInput.moveDir : 0f;
    public Action<Vector2> OnShootIntent;

    private void Start() => gameInput.OnTap += InvokeShootIntent;

    private void InvokeShootIntent(Vector2 tapPos) => OnShootIntent.Invoke(tapPos);
}
