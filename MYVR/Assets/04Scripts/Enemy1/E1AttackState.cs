using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1AttackState : State<Enemy1>
{
    private float _curTime;
    private float _maxTime = 0.5f;

    int randomAttackIndex;

    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        _curTime = 0f;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        randomAttackIndex = Random.Range(0, 2);
        float rot = 0;
        Vector3 addPos = Vector3.zero;
        switch(randomAttackIndex)
        {
            case 0:
                rot = 15f;
                addPos = new Vector3(-0.1f,-0.7f,0f);
                break;
            case 1:
                rot = -49f;
                addPos = new Vector3(0f, -0.7f, 0f);
                break;
        }

        ParingMaker.instance.SpawnSwordParing(1f, enemy.gameObject, rot, addPos);
    }

    public override void Execute(Enemy1 enemy)
    {
        _curTime += Time.deltaTime;

        if(_curTime>_maxTime)
        {            
            enemy.Animator.Play($"Attack{randomAttackIndex}", 0, 0);
            _curTime = -10f;
        }

        if(enemy.StunHandler.IsStunned)
            enemy.ChangeState(Enemy1State.Stuned);

        if (enemy.DamageHandler.IsDamaged)
            enemy.AvoidHandler.GetDamagedWhileAttackState();
    }

    public override void FixedExecute(Enemy1 enemy)
    {
    }

    public override void Exit(Enemy1 enemy)
    {
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
