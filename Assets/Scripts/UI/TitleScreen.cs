using UnityEngine;
using UnityEngine.UI;

public class TitleScreen : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    private void Start()
    {
        playButton.onClick.AddListener(OnPlay);
        quitButton.onClick.AddListener(OnQuit);
    }
    private void OnPlay()
    {
        GameStateManager.Instance.ChangeState("Playing");
        playButton.enabled = false;
    }
    private void OnQuit()
    {
        Application.Quit();
        quitButton.enabled = false;
    }
}
