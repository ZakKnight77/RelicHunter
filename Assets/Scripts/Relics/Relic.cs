using UnityEngine;
using UnityEngine.Events;

public class Relic : MonoBehaviour
{
    public UnityEvent collected;

    private bool isCollected = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            isCollected = true;
            collected.Invoke();
            Destroy(gameObject);
        }
    }
}
