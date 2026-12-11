using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PauseMenu : MonoBehaviour
{
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button returnToMenuButton;
    [SerializeField] private InputActionReference pauseKey;
    [SerializeField] private GameObject pauseMenuUI;

    private bool pauseEnabled = false;

    private void Start()
    {
        resumeButton.onClick.AddListener(Unpause);
        returnToMenuButton.onClick.AddListener(OnReturnToMenuPressed);

        Unpause();
    }

    private void Update()
    {
        if (pauseKey.action.WasPressedThisFrame())
        {
            if (pauseEnabled)
                Unpause();
            else
                Pause();
        }
    }

    private void Pause()
    {
        pauseEnabled = true;
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0;
    }

    private void Unpause()
    {
        pauseEnabled = false;
        Time.timeScale = 1;
        pauseMenuUI.SetActive(false);
    }

    private void OnReturnToMenuPressed()
    {
        Time.timeScale = 1;
        GameStateManager.Instance.ChangeState("MainMenu");
    }
}

