using System;
using UnityEngine;

[RequireComponent(typeof(StateMachine))]
public class SlimeController : MonoBehaviour, IStateEvent
{
    public Action<StateBase> OnStateChange { get; set; }

    private StateBase _idle;
    private StateBase _move;
    
    public StateBase Idle => _idle;
    public StateBase Move => _move;
    
    private void Awake()
    {
        _idle = new SlimeIdle(this);
        _move = new SlimeMove(this);
    }

    private void Start()
    {
        OnStateChange?.Invoke(_idle);
    }

    public void SetState(StateBase state)
    {
        OnStateChange?.Invoke(state);
    }
}
