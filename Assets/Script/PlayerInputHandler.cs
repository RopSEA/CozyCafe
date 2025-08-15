using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private PlayerInputActions _inputActions;

    public bool movementEnabled = true;
    public bool cameraEnabled = true;

    public Vector2 MoveInput { get; private set; }
    public Vector2 LookInput { get; private set; }
    public bool DashPressed { get; private set; }

    #region Input Actions Initialization
    private void Awake()
    {
        _inputActions = new PlayerInputActions();
    }

    private void OnEnable()
    {
        _inputActions.Enable();

        _inputActions.Player.Move.performed += SetMove;
        _inputActions.Player.Move.canceled += SetMove;

        _inputActions.Player.Look.performed += SetLook;
        _inputActions.Player.Look.canceled += SetLook;

        _inputActions.Player.Dash.performed += SetDash;
    }

    private void OnDisable()
    {
        _inputActions.Disable(); 
        
        _inputActions.Player.Move.performed -= SetMove;
        _inputActions.Player.Move.canceled -= SetMove;

        _inputActions.Player.Look.performed -= SetLook;
        _inputActions.Player.Look.canceled -= SetLook;

        _inputActions.Player.Dash.performed -= SetDash;
    }
    #endregion

    private void Update()
    {
        // Values for actions that require "on button press" (as opposed to "on button hold") event should be set to false here
        // There's probably a better way to do it but idk
        DashPressed = false;
    }

    private void SetMove(InputAction.CallbackContext ctx) 
    {
        if (movementEnabled)
            MoveInput = ctx.ReadValue<Vector2>();
        else
            MoveInput = Vector2.zero;
    }

    private void SetLook(InputAction.CallbackContext ctx)
    {
        if (cameraEnabled)
            LookInput = ctx.ReadValue<Vector2>();
        else
            LookInput = Vector2.zero;
    }
    private void SetDash(InputAction.CallbackContext ctx)
    {
        if (movementEnabled)
            DashPressed = ctx.ReadValueAsButton();
    }
}
