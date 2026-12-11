using UnityEngine;
using UnityEngine.Events;

public class RelicManager : MonoBehaviour
{
    public UnityEvent<int, int> RelicsCollectedChanged = new UnityEvent<int, int>();

    private int RelicsCollected = 0;
    private int RelicsNeeded = 0;
    private bool active = false;

    // call on play state
    public void StartRelicCollecting()
    {
        RelicsCollected = 0;
        CheckAllRelics();
        RelicsCollectedChanged.Invoke(RelicsCollected, RelicsNeeded);
        active = true;
    }
    public bool IsActive()
    {
        return active;
    }
    public int GetRelicsCollected()
    {
        return RelicsCollected;
    }
    public int GetRelicsNeeded()
    {
        return RelicsNeeded;
    }
    // search through all relics in scene, connecting signals etc.
    private void CheckAllRelics()
    {
        foreach (GameObject g in GameObject.FindGameObjectsWithTag("Relic"))
        {
            RelicsNeeded++;
            g.GetComponent<Relic>().collected.AddListener(OnRelicCollected);
        }
    }
    private void OnRelicCollected()
    {
        RelicsCollected++;
        // all relics collected, complete level
        if (RelicsCollected >= RelicsNeeded)
        {
            LevelManager.Instance.CompletedLevel();
            Debug.Log("Change state");
            GameStateManager.Instance.ChangeState("LevelSelect");
        }
        RelicsCollectedChanged.Invoke(RelicsCollected, RelicsNeeded);
    }
}
