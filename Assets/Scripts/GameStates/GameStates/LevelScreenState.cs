using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelScreenState : State
{
    public override void Enter()
    {
        SceneManager.LoadScene("LevelScene");
    }
}
