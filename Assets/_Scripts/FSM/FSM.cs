using UnityEngine;

public class FSM
{
    public State curentState;

    public FSM()
    {

    }

    public void Init(State startState)
    {
        curentState = startState;
        curentState.Enter();
    }

    public void ChangeState(State state)
    {
        curentState.Exit();
        curentState = state;
        curentState.Enter();
    }
}
