using System;
using UnityEngine;
using UnityEngine.InputSystem;

// public enum PlayerState
// {
//     Idle, Attack
// }

public class PlayerController : MonoBehaviour, IStateEvent, IDamageable
{
    [SerializeField] private InputActionReference _attackInput;
    [SerializeField] private InputActionReference _damageInput;
    
    //private StateMachine _stateMachine = new();
    private StateBase _idle;
    private StateBase _attack;
    private StateBase _dead;
    
    public Action<StateBase> OnStateChange { get; set; }

    public InputActionReference AttackInputRef => _attackInput;
    public StateBase Idle => _idle;
    public StateBase Attack => _attack;

    private void Awake()
    {
        _idle = new IdleState(this);
        _attack = new AttackState(this);
        _dead = new DeadState(this);

        //_stateMachine.ChangeState(_idle);
    }
    
    private void OnEnable()
    {
        _attackInput.action.Enable();
        _damageInput.action.Enable();
        _damageInput.action.performed += OnDamageInput;
        //_attackInput.action.performed += OnAttackInput;
    }

    private void Start()
    {
        OnStateChange?.Invoke(_idle);
    }

    public void SetState(StateBase state)
    {
        OnStateChange?.Invoke(state);
    }

    private void OnDamageInput(InputAction.CallbackContext ctx)
    {
        TakeDamage(1);
    }

    public void TakeDamage(int damage)
    {
        // 원래라면 체력 깎기 하지만 지금은 바로 죽는다로
        
        // if(체력이 0 이하라면)
        OnStateChange?.Invoke(_dead);
    }
    
    
    
    
    
    private void Update()
    {
        // 상태머신의 Update 호출
        //_stateMachine.Update();
    }
    
    // private void OnAttackInput(InputAction.CallbackContext context)
    // {
    //     // 상태머신에서 Attack 상태로 변경
    //     //_stateMachine.ChangeState(_attack);
    //     OnStateChange?.Invoke(_attack);
    // }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    // private void Update()
    // {
    //     switch (_state)
    //     {
    //         case PlayerState.Idle:
    //             IdleExcute();
    //             break;
    //         case PlayerState.Attack:
    //             AttackExcute();
    //             break;
    //     }
    // }

    // private void IdleExcute()
    // {
    //     Debug.Log("Idle Excute");
    // }
    //
    // private void AttackExcute()
    // {
    //     Debug.Log("공격");
    //     _state = PlayerState.Idle;
    // }

    // private void OnAttackInput(InputAction.CallbackContext context)
    // {
    //     _state = PlayerState.Attack;
    // }
}
