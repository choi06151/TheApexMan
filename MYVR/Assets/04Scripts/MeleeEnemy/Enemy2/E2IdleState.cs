using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2IdleState : State<Enemy2>
{
    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("IdleState");
        enemy.Animator.applyRootMotion = true;
        enemy.Animator.Play("RollAndRun",0,0);
    }

    public override void Execute(Enemy2 enemy)
    {
        enemy.transform.position += new Vector3(enemy.Animator.deltaPosition.x /2, 0,enemy.Animator.deltaPosition.z/2);
        enemy.transform.rotation *= enemy.Animator.deltaRotation;
    }

    public override void FixedExecute(Enemy2 enemy)
    {
    }

    public override void Exit(Enemy2 enemy)
    {
        enemy.Animator.applyRootMotion = false;
    }
}