using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; } //lo podemos coger pero no modificar
    public bool SprintHeld { get; private set; }

    public event Action JumpPressed;

    public event Action CrouchPressed;

    public event Action DiePressed;

    private InputAction moveAction;

    private InputAction sprintAction;

    private InputAction jumpAction;

    private InputAction crouchAction;

    private InputAction dieAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        sprintAction = InputSystem.actions.FindAction("Sprint");
        jumpAction = InputSystem.actions.FindAction("Jump");
        crouchAction = InputSystem.actions.FindAction("Crouch");
        dieAction = InputSystem.actions.FindAction("Die");
    }

    private void OnEnable()
    {
        //moveAction.performed += OnMove;
    }

    private void OnDisable()
    {
        
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
