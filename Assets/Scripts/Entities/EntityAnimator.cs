using UnityEngine;

public class EntityAnimator : MonoBehaviour
{
    [SerializeField] private Animator anim;
    [SerializeField] private StateMachine sMachine;

    private void Start()
    {
        sMachine.StateChanged.AddListener(OnStateChanged);
    }
    private void OnStateChanged(string newState)
    {
        anim.Play(newState);
    }
}
