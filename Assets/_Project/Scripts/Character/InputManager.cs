using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class InputManager : MonoBehaviour
{
    private PlayerInput _playerInput;

    public Vector2 Movement { get; private set; }
    public bool IsJump { get; private set; }
    public bool IsSprint { get; private set; }
    public Vector2 MouseMovement { get; private set; }

    private void Awake()
    {
        if (_playerInput == null)
        {
            _playerInput = GetComponent<PlayerInput>();
        }
    }

    private void OnEnable()
    {
        _playerInput.onActionTriggered += OnInputTriggered;
    }

    private void OnDisable()
    {
        _playerInput.onActionTriggered -= OnInputTriggered;
    }

private void OnInputTriggered(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                Movement = context.ReadValue<Vector2>();
                break;
            case "Jump":
                if(context.performed) IsJump = true;
                else if (context.canceled) IsJump = false;
                break;
            case "Sprint":
                if(context.performed)  IsSprint = true;
                else if (context.canceled) IsSprint = false;
                break;
            case "Look" :
                MouseMovement = context.ReadValue<Vector2>();
                break;
        }
    }
}
