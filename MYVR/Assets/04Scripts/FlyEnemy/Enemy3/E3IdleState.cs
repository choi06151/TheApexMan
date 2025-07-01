using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E3IdleState : State<Enemy3>
{
    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("IdleState");
 
    }

    public override void Execute(Enemy3 enemy)
    {
        
    }

    public override void FixedExecute(Enemy3 enemy)
    {
    }

    public override void Exit(Enemy3 enemy)
    {
    }
}