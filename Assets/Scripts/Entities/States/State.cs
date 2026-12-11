using UnityEngine;
using UnityEngine.Events;

public class State: MonoBehaviour
{
    public UnityEvent<string> Transition = new UnityEvent<string>();

    public virtual void Enter()
    {
    }
    public virtual void Exit()
    {

    }
    public virtual void StateUpdate()
    {

    }
}
