using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// used to activate the level select when near an interactable.
public class LevelSelectBeginTrigger : MonoBehaviour
{
    [SerializeField] private InputActionReference inputButton;
    [SerializeField] private float interactionRange = 3f;
    private bool isSelected = false;

    private void LateUpdate()
    {
        if (inputButton.action.IsPressed() && isPlayerClose() && !isSelected)
        {
            isSelected = true;
            GameStateManager.Instance.ChangeState("LevelSelect");
        }
    }
    private bool isPlayerClose()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            return (p.transform.position - transform.position).magnitude <= interactionRange;
        }
        return false;
    }
}
