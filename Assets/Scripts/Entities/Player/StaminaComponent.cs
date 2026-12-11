using UnityEngine;

public class StaminaComponent : MonoBehaviour
{
    [SerializeField] private Player player;

    private float CurStamina = 100f;
    private bool isSprinting = false;

    private void Start()
    {
        // update stamina on data initilisation
        player.dataSet.AddListener(() => { CurStamina = GetMaxStamina(); });
    }
    private void Update()
    {
        if (player.GetEntityData() == null) { return; }

        // decrease stamina while sprinting or increase stamina naturally
        if (isSprinting)
        {
            CurStamina -= Time.deltaTime * (player.GetEntityData() as PlayerData).SprintStaminaCost;
        }
        else
        {
            CurStamina += Time.deltaTime * (player.GetEntityData() as PlayerData).NaturalStaminaIncrease;
        }
        CurStamina = Mathf.Clamp(CurStamina, 0f, GetMaxStamina());
    }
    public bool CanDodge()
    {
        return CurStamina >= (player.GetEntityData() as PlayerData).DodgeStaminaCost;
    }
    // call when starting a dodge to decrease dodge stamina
    public void HasDodged()
    {
        CurStamina -= (player.GetEntityData() as PlayerData).DodgeStaminaCost;
    }
    public void SetSprint(bool b)
    {
        isSprinting = b;
    }
    public bool IsSprinting()
    {
        return isSprinting;
    }
    /// <summary>
    /// This function is called to check if the sprint should be cancelled while the sprint is still active
    /// </summary>
    public bool CanSprintOnStillSprinting()
    {
        return CurStamina >= (player.GetEntityData() as PlayerData).InSprintStamCost;
    }
    /// <summary>
    /// this condition is only for trying to enter the sprint state
    /// from the move state, there will need to be a min threshold to begin sprinting.
    /// This is to event the sprint stamina basically being ineffective.
    /// </summary>
    public bool CanSprintOnNotSprinting()
    {
        return CurStamina >= (player.GetEntityData() as PlayerData).EnterSprintStamCost;
    }
    public float GetCurStamina()
    {
        return CurStamina;
    }
    public float GetMaxStamina()
    {
        if (player.GetEntityData() == null) { return 0f; }
        return (player.GetEntityData() as PlayerData).Stamina;
    }
}
