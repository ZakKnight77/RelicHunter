using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

// this tool can: create enemies given a data ID and position, place relics at positions
public class RelicCreatorWindow : EditorWindow
{
    private string enemyPrefabPath = "Assets/Prefabs/Entities/Enemy.prefab";
    private string relicPrefabPath = "Assets/Prefabs/Relics/Relic.prefab";

    [MenuItem("Window/RelicCreatorWindow")]
    public static void ShowWindow()
    {
        RelicCreatorWindow wnd = GetWindow<RelicCreatorWindow>();
        wnd.titleContent = new GUIContent("Relic Creator");
    }

    public void CreateGUI()
    {
        VisualElement root = rootVisualElement;

        // create enemy
        Label label = new Label("Create enemy (select parent game object)");
        root.Add(label);

        TextField pathField = new TextField("Enter path of enemy data: ");
        root.Add(pathField);

        Vector3Field enemyPositionField = new Vector3Field("Position: ");
        root.Add(enemyPositionField);

        Button addEnemyButton = new Button(() =>
        {
            EnemyData data = AssetDatabase.LoadAssetAtPath<EnemyData>(pathField.value);
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(enemyPrefabPath);

            var enemy = Instantiate(prefabAsset, Selection.activeGameObject.transform);
            enemy.transform.position = enemyPositionField.value;

            enemy.GetComponent<Enemy>().SetEntityData(data);
        })
        {
            text = "Create enemy"
        };
        root.Add(addEnemyButton);

        // place relics
        root.Add(new Label("Relic creation (select parent game object)"));

        Vector3Field relicPosField = new Vector3Field("Position: ");
        root.Add(relicPosField);

        Button addRelicButton = new Button(() =>
        {
            GameObject prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(relicPrefabPath);

            var relic = Instantiate(prefabAsset, Selection.activeGameObject.transform);
            relic.transform.position = relicPosField.value;
        })
        {
            text = "Create relic"
        };
        root.Add(addRelicButton);
    }
}