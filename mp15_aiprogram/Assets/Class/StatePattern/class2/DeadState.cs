using UnityEngine;

public sealed class DeadState : StateBase
{
    //public DeadState(PlayerController controller) : base(controller) { }

    private PlayerController _controller;

    public DeadState(PlayerController controller)
    {
        _controller = controller;
    }
    
    public override void Enter()
    {
        Debug.Log("죽음");
    }

    public override void Update()
    {
        // 공격했다 치고
        Debug.Log("...");
    }

    public override void Exit()
    {
    }
}
