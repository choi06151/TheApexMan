using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : State<Enemy>
{
    public override void Enter(Enemy enemy)
    {
        Debug.Log("IdleState");
        enemy.Animator.applyRootMotion = true;
        enemy.Animator.Play("RollAndRun",0,0);
    }

    public override void Execute(Enemy enemy)
    {
        enemy.transform.position += new Vector3(enemy.Animator.deltaPosition.x /2, 0,enemy.Animator.deltaPosition.z/2);
        enemy.transform.rotation *= enemy.Animator.deltaRotation;
    }

    public override void FixedExecute(Enemy enemy)
    {
    }

    public override void Exit(Enemy enemy)
    {
        enemy.Animator.applyRootMotion = false;
    }
}