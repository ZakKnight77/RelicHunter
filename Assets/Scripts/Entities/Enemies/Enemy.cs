using System;
using UnityEngine;


public class Enemy : Entity
{
    private Player targetPlayer;

    public override void Start()
    {
        base.Start();
        // get player ref for child components
        try
        {
            targetPlayer = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }
        // in case no player
        catch (Exception e)
        {
            Debug.Log(e);
        }
    }
    private void Update()
    {
        if (targetPlayer != null)
        {
            transform.LookAt(targetPlayer.transform);
            Vector3 euler = transform.rotation.eulerAngles;
            transform.rotation = Quaternion.Euler(0, euler.y, euler.z);
        }
    }
    public Player GetTargetPlayer()
    {
        return targetPlayer;
    }
}
