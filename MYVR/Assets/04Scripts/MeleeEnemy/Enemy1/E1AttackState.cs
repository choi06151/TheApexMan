using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1AttackState : State<Enemy1>
{
    private float _maxTime;
    private float _parringExistTime;
    private float _attack0Rot;
    private Vector3 _attack0AddPos;
    private float _attack1Rot;
    private Vector3 _attack1AddPos;

    private int _randomAttackIndex;
    private float _curTime;

    public E1AttackState(float maxTime, float parringExistTime, float attack0Rot, Vector3 attack0AddPos, float attack1Rot, Vector3 attack1AddPos)
    {
        _maxTime = maxTime;
        _parringExistTime = parringExistTime;
        _attack0Rot = attack0Rot;
        _attack1Rot = attack1Rot;
        _attack0AddPos = attack0AddPos;
        _attack1AddPos = attack1AddPos;
    }

    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
        _curTime = 0f;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        _randomAttackIndex = Random.Range(0, 2);
        enemy.Animator.SetFloat("attackIndex", _randomAttackIndex);
        float rot = 0;
        Vector3 addPos = Vector3.zero;
        switch(_randomAttackIndex)
        {
            case 0:
                rot = _attack0Rot;
                addPos = _attack0AddPos;
                break;
            case 1:
                rot = _attack1Rot;
                addPos = _attack1AddPos;
                break;
        }

        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);
    }

    public override void Execute(Enemy1 enemy)
    {
        _curTime += Time.deltaTime;

        if(_curTime>_maxTime)
        {
            enemy.Animator.SetTrigger("doAttack");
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
