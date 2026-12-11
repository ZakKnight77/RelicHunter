using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class StateMachine : MonoBehaviour
{
    public UnityEvent<string> StateChanged = new UnityEvent<string>();

    [SerializeField] private string StartState = "Idle";
    [SerializeField] private bool doesDebug = false;

    private Dictionary<string, State> states = new Dictionary<string, State>();
    private string currentState = "";

    private void Start()
    {
        BuildStateDict();
        if (StartState != "")
        {
            TransitionTo(StartState);
        }
    }
    // During update, call the update function on the current child state.
    private void FixedUpdate()
    {
        if (states.ContainsKey(currentState))
        {
            states[currentState].StateUpdate();
        }
    }
    // Called by a child state when requesting to change to a different state based on conditions.
    // Calls the exit function on the old state and the enter function on the new state.
    public void TransitionTo(string NewState)
    {
        if (states.ContainsKey(NewState) && NewState != currentState)
        {
            if (states.ContainsKey(currentState))
            {
                states[currentState].Exit();
            }
            currentState = NewState;
            states[currentState].Enter();

            if (doesDebug)
            {
                Debug.Log("Entering: " + currentState);
            }

            StateChanged.Invoke(currentState);
        }
    }
    // Build the state machine using the child states under the game object.
    private void BuildStateDict()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            State childState = transform.GetChild(i).GetComponent<State>();
            childState.Transition.AddListener(TransitionTo);
            states.Add(transform.GetChild(i).name, childState);
        }
    }
}
