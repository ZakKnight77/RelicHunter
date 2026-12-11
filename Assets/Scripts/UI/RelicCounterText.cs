using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class RelicCounterText : MonoBehaviour
{
    [SerializeField] private RelicManager relicManager;

    private void Start()
    {
        gameObject.SetActive(false);  // hide self initially
        relicManager.RelicsCollectedChanged.AddListener(UpdateUI);

        if (relicManager.IsActive())
        {
            UpdateUI(relicManager.GetRelicsCollected(), relicManager.GetRelicsNeeded());
        }
    }
    private void UpdateUI(int curRelic, int mxRelic)
    {
        gameObject.SetActive(true);
        GetComponent<TextMeshProUGUI>().text = "Relics collected: " + curRelic.ToString() + " / " + mxRelic.ToString();
    }
}
