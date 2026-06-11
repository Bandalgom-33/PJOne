using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class InputManager : MonoBehaviour
{
    [SerializeField]private PlayerInput playerInput;

    public static Vector2 Movement { get; private set; }
    public static bool IsJump { get; private set; }
    public static bool IsSprint { get; private set; }
    public static Vector2 MouseMovement { get; private set; }
    public static bool IsZoom{ get; private set; } 
    public static bool IsTap { get; private set; } =false;
    public static bool IsAttack { get; private set; } = false;
    
    private InputAction _lookAction;
    private InputAction _zoomAction;

    private void Start()
    {
        _lookAction = playerInput.actions["Look"];
        _zoomAction = playerInput.actions["Zoom"];
    }

    private void Update()
    {
        if (_lookAction != null)
        {
            MouseMovement = _lookAction.ReadValue<Vector2>();
        }

        if (_zoomAction != null)
        {
            if (_zoomAction.inProgress)
            {
                IsZoom = true;
            }
            else
            {
                IsZoom = false;
            }
        }
    }

    private void OnEnable()
    {
        playerInput.onActionTriggered += OnInputTriggered;
    }

    private void OnDisable()
    {
        playerInput.onActionTriggered -= OnInputTriggered;
    }

    private void OnInputTriggered(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                Movement = context.ReadValue<Vector2>();
                break;
            case "Jump":
                if (context.performed) IsJump = true;
                else if (context.canceled) IsJump = false;
                break;
            case "Sprint":
                if (context.performed) IsSprint = true;
                else if (context.canceled) IsSprint = false;
                break;
            case "Tap":
                IsTap = !IsTap;
                break;
            case "Attack":
                if (context.performed) IsAttack = true;
                else if (context.canceled) IsAttack = false;
                break;
                
        }
    }
    public static void EndJump()
    {
        IsJump = false;
    }

    public static void EndAttack()
    {
        IsAttack =false;
    }
}
