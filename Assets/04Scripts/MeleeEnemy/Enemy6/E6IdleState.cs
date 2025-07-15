using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6IdleState : State<Enemy6>
{
    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("IdleState");
        enemy.Animator.applyRootMotion = true;
        enemy.Animator.Play("RollAndRun", 0, 0);
    }

    public override void Execute(Enemy6 enemy)
    {
        enemy.transform.position += new Vector3(enemy.Animator.deltaPosition.x / 2, 0, enemy.Animator.deltaPosition.z / 2);
        enemy.transform.rotation *= enemy.Animator.deltaRotation;
    }

    public override void FixedExecute(Enemy6 enemy)
    {
    }

    public override void Exit(Enemy6 enemy)
    {
        enemy.Animator.applyRootMotion = false;
    }
}