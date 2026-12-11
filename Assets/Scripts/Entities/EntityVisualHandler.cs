using UnityEngine;
using UnityEngine.U2D.Animation;


[RequireComponent(typeof(SpriteLibrary))]
public class EntityVisualHandler : MonoBehaviour
{
    [SerializeField] private Entity entity;

    private void Start()
    {
        entity.dataSet.AddListener(OnDataSet);
    }
    private void OnDataSet()
    {
        var dta = entity.GetEntityData();
        GetComponent<SpriteLibrary>().spriteLibraryAsset = dta.spriteLibrary;
        transform.localPosition = dta.assetOffset;
    }
}
