using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathState : State
{
    public override void Enter()
    {
        SceneManager.LoadScene("DeathScene");
    }
}
