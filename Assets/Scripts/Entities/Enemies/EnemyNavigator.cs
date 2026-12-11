using TreeEditor;
using UnityEngine;
using UnityEngine.AI;

public class EnemyNavigator : MonoBehaviour
{
    [SerializeField] private float reCalcTime = 0.5f;

    private Vector3 targetPosition;

    private float calcTimer;
    private int CurPoint = 0;
    private Vector3[] curPath = new Vector3[0];


    private void Start()
    {
        calcTimer = reCalcTime;
    }
    private void Update()
    {
        if (calcTimer > 0)
        {
            calcTimer -= Time.deltaTime;
        }
        else
        {
            calcTimer = reCalcTime;
            RecalcPath();
        }
    }
    public void SetTargetPosition(Vector3 targ)
    {
        targetPosition = targ;
    }
    public bool HasReachedTarget()
    {
        return CurPoint == curPath.Length - 1;
    }
    public Vector3 GetNextPoint()
    {
        if (curPath.Length == 0)
        {
            return transform.position;
        }
        // if close to next point
        if ((transform.position - curPath[CurPoint]).magnitude <= 0.3)
        {
            // if not the last point, advance to the next point along the path
            if (CurPoint != curPath.Length - 1)
            {
                CurPoint++;
            }
        }
        // returns the current point to move toward
        return curPath[CurPoint];
    }
    private void RecalcPath()
    {
        NavMeshPath result = new NavMeshPath();
        NavMesh.CalculatePath(transform.position, targetPosition, NavMesh.AllAreas, result);

        if (result.corners.Length == 0)
        {
            return;
        }

        CurPoint = 0;
        curPath = result.corners;
        CurPoint %= result.corners.Length;
    }
}
