using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    
    //[SerializeField] private PlayerControls _inputAction;
    //[SerializeField] private PlayerInput _playerInput;
    // [SerializeField] private Vector2 _moveInput;
    //private MyInputActions _inputActions;

    [SerializeField] private Vector2 _moveInput;
    [SerializeField] private InputActionReference _moveInputAction;
    [SerializeField] private InputActionReference _jumpInputAction;
    //[SerializeField] private InputAction _ii;
    
    private void Awake()
    {
        //_inputActions = new MyInputActions();
    }

    private void OnEnable()
    {
        // started
        // performed
        // canceled
        // _inputActions.Enable();
        // _inputActions.Player.Enable();
        // _inputActions.Player.Move.performed += OnMove;
        //_inputAction.Player.Move.performed += OnMove;
        //_inputActions.actions["Move"].performed += OnMove;
        //_inputActions.actions["Move"].canceled += OnMoveStop;
        
        
        _moveInputAction.action.Enable();
        _moveInputAction.action.performed += OnMove;
    }
    
    private void Update()  
    {  
        //Move();  
    }
    
    // public void OnMove(InputValue value)  
    // {  
    //     _moveInput = value.Get<Vector2>();
    //     Debug.Log(_moveInput);
    // }
    
    public void OnMove(InputAction.CallbackContext context)  
    {  
        _moveInput = context.ReadValue<Vector2>();
        Debug.Log(_moveInput);
    }

    public void OnMoveStop(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
        Debug.Log(_moveInput);
    }
    
    public void OnJump()  
    {  
        // 값이 변하는게 아니라 단순히 눌리는거라 매개변수 없어도 됨
        Debug.Log("PlayerMover: Jump 액션이 들어왔습니다.");  
    }
    
    // private void Move()  
    // {  
    //     Vector3 direction = new Vector3(_moveInput.x, 0f, _moveInput.y);  
    //     transform.Translate(direction * _moveSpeed * Time.deltaTime);  
    // }
}
