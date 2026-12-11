using UnityEngine;
using UnityEngine.UI;

public class DeathScreen : MonoBehaviour
{
    [SerializeField] private Button restartButton;
    [SerializeField] private Button goHomeButton;
    [SerializeField] private Button goMenuButton;

    private void Start()
    {
        restartButton.onClick.AddListener(OnRestart);
        goHomeButton.onClick.AddListener(OnGoHome);
        goMenuButton.onClick.AddListener(OnGoMenu);
    }
    private void OnRestart()
    {
        GameStateManager.Instance.ChangeState("Playing");
        restartButton.enabled = false;
    }
    private void OnGoHome()
    {
        GameStateManager.Instance.SetNextLevelToLoad("HOME");
        GameStateManager.Instance.ChangeState("Playing");
        goHomeButton.enabled = false;
    }
    private void OnGoMenu()
    {
        GameStateManager.Instance.ChangeState("MainMenu");
        goMenuButton.enabled = false;
    }
}
