using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze1IdleState : State<Boss1>
{
    public override void Enter(Boss1 enemy)
    {
        Debug.Log("IdleState");
        enemy.ChangeState(Boss1State.Phaze1Walk);
        // enemy.Animator.applyRootMotion = true;
        // enemy.Animator.Play("RollAndRun", 0, 0);
    }

    public override void Execute(Boss1 enemy)
    {
        // enemy.transform.position += new Vector3(enemy.Animator.deltaPosition.x / 2, 0, enemy.Animator.deltaPosition.z / 2);
        // enemy.transform.rotation *= enemy.Animator.deltaRotation;
    }

    public override void FixedExecute(Boss1 enemy)
    {
    }

    public override void Exit(Boss1 enemy)
    {
        // enemy.Animator.applyRootMotion = false;
    }
}