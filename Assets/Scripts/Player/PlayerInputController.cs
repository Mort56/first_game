using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerInputController : MonoBehaviour
{
    private PlayerInputAction _inputActions;

    public Vector2 MoveInput { get; private set; }
    public bool IsRunPressed { get; private set; }
    public bool IsInteractButtonPressed { get; private set; }
    public bool IsAnyButtonPressed { get; private set; }

    public static PlayerInputController Instance { get; private set; }
    public event Action OnInteractPressed;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _inputActions = new PlayerInputAction();

        _inputActions.Player.Movement.performed += OnMove;
        _inputActions.Player.Movement.canceled += OnMove;

        _inputActions.Player.Run.performed += OnRun;
        _inputActions.Player.Run.canceled += OnRun;

        _inputActions.Player.InteractableButton.performed += OnInteract;
        _inputActions.Player.InteractableButton.canceled += OnInteract;

        _inputActions.Player.AnyKey.performed += OnAnyButtonPressed;
        _inputActions.Player.AnyKey.canceled += OnAnyButtonPressed;
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
        
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void OnRun(InputAction.CallbackContext context)
    {
        IsRunPressed = context.performed;
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        IsInteractButtonPressed = context.performed;

        if (context.performed)
            OnInteractPressed?.Invoke();
    }

    private void OnAnyButtonPressed(InputAction.CallbackContext context)
    {
        IsAnyButtonPressed = context.performed;
    }

    private void OnDestroy()
    {
        _inputActions.Dispose();
    }
}