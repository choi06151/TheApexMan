using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E4IdleState : State<Enemy4>
{
    public override void Enter(Enemy4 enemy)
    {
        Debug.Log("IdleState");

    }

    public override void Execute(Enemy4 enemy)
    {

    }

    public override void FixedExecute(Enemy4 enemy)
    {
    }

    public override void Exit(Enemy4 enemy)
    {
    }
}