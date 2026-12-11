using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    [Header("UI Refs")]
    [SerializeField] private TextMeshProUGUI stamText;
    [SerializeField] private Slider stamBar;

    [Header("External Refs")]
    [SerializeField] private StaminaComponent staminaComponent;

    private void LateUpdate()
    {
        if (staminaComponent != null)
        {
            float cur = Mathf.Floor(staminaComponent.GetCurStamina());
            float mx = Mathf.Floor(staminaComponent.GetMaxStamina());

            stamText.text = "Stamina: " + cur.ToString() + " / " + mx.ToString();
            stamBar.value = cur / mx;
        }
    }
}
