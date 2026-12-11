using UnityEngine;


public class Billboard : MonoBehaviour
{
    void LateUpdate()
    {
        var target = Camera.main.transform.position;
        target.y = transform.position.y;
        transform.LookAt(target);
    }
}
