using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("UI Refs")]
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private Slider hpBar;

    [Header("External Refs")]
    [SerializeField] private HealthComponent healthComponent;

    private void Start()
    {
        if (healthComponent == null) { return; }
        healthComponent.HealthChanged.AddListener(UpdateUI);
        UpdateUI(healthComponent.GetCurHealth(), healthComponent.GetMaxHealth());
    }
    private void UpdateUI(float curHp, float maxHp)
    {
        hpText.text = "Health: " + curHp.ToString() + " / " + maxHp.ToString();
        hpBar.value = curHp / maxHp;
    }
}
