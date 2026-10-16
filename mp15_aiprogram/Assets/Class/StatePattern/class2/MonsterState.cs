using UnityEngine;

public class SlimeIdle : StateBase
{
    private SlimeController _controller;
    private float _elapsedTime;

    public SlimeIdle(SlimeController controller)
    {
        _controller = controller;
    }
    
    public override void Enter()
    {
        Debug.Log("슬라임 Idle enter");
        _elapsedTime = 0;
    }

    public override void Update()
    {
        Debug.Log("슬라임 Idle update");
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime > 2.0f)
        {
            _controller.SetState(_controller.Move);
        }
    }
    
    public override void Exit()
    {
        Debug.Log("슬라임 Idle exit");
    }
}

public class SlimeMove : StateBase
{
    private SlimeController _controller;
    private float _elapsedTime;

    public SlimeMove(SlimeController controller)
    {
        _controller = controller;
    }
    
    public override void Enter()
    {
        Debug.Log("슬라임 move enter");
        _elapsedTime = 0;
    }

    public override void Update()
    {
        Debug.Log("슬라임 move update");
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime > 2.0f)
        {
            _controller.SetState(_controller.Idle);
        }
    }
    
    public override void Exit()
    {
        Debug.Log("슬라임 move exit");
    }
}