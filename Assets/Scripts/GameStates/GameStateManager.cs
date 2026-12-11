using UnityEngine;

[RequireComponent(typeof(StateMachine))]
[DefaultExecutionOrder(10000)]
public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    [SerializeField] private string defaultStart = "MainMenu";

    private string NextLevelToLoad = "HOME";
    private bool doLoadInitial = false;

    public void Awake()
    {
        DontDestroyOnLoad(gameObject);
        if (Instance == null)
        {
            Instance = this;
            doLoadInitial = true;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        if (doLoadInitial)
        {
            GetComponent<StateMachine>().TransitionTo(defaultStart);
        }
    }
    public void ChangeState(string State)
    {
        // if not a valid game state nothing occurs
        GetComponent<StateMachine>().TransitionTo(State);
    }
    public void SetNextLevelToLoad(string nextLevelToLoad)
    {
        NextLevelToLoad = nextLevelToLoad;
    }
    public string GetNextLevelToLoad()
    {
        return NextLevelToLoad;
    }
}
