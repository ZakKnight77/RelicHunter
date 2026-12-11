using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelect : MonoBehaviour
{
    [SerializeField] private GameObject levelSelectPrefab;
    [SerializeField] private RectTransform levelSelectParent;

    private void Start()
    {
        ClearUI();
        BuildUI();
    }
    private void BuildUI()
    {
        foreach (string lvl in LevelManager.Instance.GetUnlockedLevels())
        {
            // create button
            var newSelect = Instantiate(levelSelectPrefab, levelSelectParent);
            newSelect.GetComponent<Button>().onClick.AddListener(() => { OnLevelButtonPressed(lvl); });

            // set display name for button text
            string lvlDisplayName = GameDataManager.Instance.GetLvlData(lvl).DisplayName;
            newSelect.GetComponentInChildren<TextMeshProUGUI>().text = lvlDisplayName; 
        }
    }
    private void ClearUI()
    {
        for (int i = 0; i < levelSelectParent.childCount; i++)
        {
            Destroy(levelSelectParent.GetChild(i).gameObject);
        }
    }
    private void OnLevelButtonPressed(string lvl)
    {
        GameStateManager.Instance.SetNextLevelToLoad(lvl);
        GameStateManager.Instance.ChangeState("Playing");
    }
}
