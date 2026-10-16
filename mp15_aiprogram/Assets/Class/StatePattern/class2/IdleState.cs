using UnityEngine;
using UnityEngine.InputSystem;

// sealed가 있으면 상속받지 못하는 클래스가 된다
public sealed class IdleState : StateBase
{
    //public IdleState(PlayerController controller) : base(controller) {}
    private PlayerController _controller;

    public IdleState(PlayerController controller)
    {
        _controller = controller;
    }
    
    public override void Enter()
    {
        Debug.Log("<color-blue>Idle 상태 진입</color>");
        _controller.AttackInputRef.action.performed += TransitionAttack;
    }

    public override void Update()
    {
        Debug.Log("<color-blue>Idle 상태</color>");
    }

    public override void Exit()
    {
        Debug.Log("<color-blue>Idle 상태 빠져나감</color>");
        _controller.AttackInputRef.action.performed -= TransitionAttack;
    }

    private void TransitionAttack(InputAction.CallbackContext obj)
    {
        _controller.SetState(_controller.Attack);
    }
}
