using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2IdleState : State<Boss2>
{
    public override void Enter(Boss2 enemy)
    {
        Debug.Log("IdleState");
        enemy.ChangeState(Boss2State.Walk);
    }

    public override void Execute(Boss2 enemy)
    {
    }

    public override void FixedExecute(Boss2 enemy)
    {
    }

    public override void Exit(Boss2 enemy)
    {
    }
}