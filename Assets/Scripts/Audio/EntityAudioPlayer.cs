using UnityEngine;

// audio playing will link up to the current state
public class EntityAudioPlayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StateMachine sMachine;

    [Header("Footstep")]
    [SerializeField] private float footstepFrequency = 0.4f;
    [SerializeField] private float sprintFrequencyIncrease = 1.2f;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource attackAudio;
    [SerializeField] private AudioSource footstepAudio;

    private float footstepCounter = 1f;
    private string curState = "";

    private void Start()
    {
        sMachine.StateChanged.AddListener(OnStateChanged);
    }
    private void Update()
    {
        if (curState == "Walk")
        {
            if (footstepCounter > 0)
            {
                footstepCounter -= Time.deltaTime;
            }
            else
            {
                footstepCounter = footstepFrequency;
                PlayFootstepAudio();
            }
        }
        else if (curState == "Sprint")
        {
            if (footstepCounter > 0)
            {
                footstepCounter -= Time.deltaTime * sprintFrequencyIncrease;
            }
            else
            {
                footstepCounter = footstepFrequency;
                PlayFootstepAudio();
            }
        }

    }
    private void OnStateChanged(string state)
    {
        curState = state;

        if (curState == "Attack")
        {
            attackAudio.pitch = Random.Range(0.9f, 1.1f);
            attackAudio.Play();
        }
    }
    private void PlayFootstepAudio()
    {
        footstepAudio.pitch = Random.Range(0.9f, 1.1f);  // randomise pitch for nicer sound
        footstepAudio.Play();
    }
}
