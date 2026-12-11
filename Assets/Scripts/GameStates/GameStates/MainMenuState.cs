using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuState : State
{
    public override void Enter()
    {
        SceneManager.LoadScene("TitleScreenScene");
    }
}
