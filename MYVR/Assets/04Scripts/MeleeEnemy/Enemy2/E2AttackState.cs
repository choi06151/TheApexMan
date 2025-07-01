using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public class E2AttackState : State<Enemy2>
{
    private float _maxTime;
    private float _parringExistTime;
    private float _attack0Rot;
    private Vector3 _attack0AddPos;
    private float _attack1Rot;
    private Vector3 _attack1AddPos;

    //private int _randomAttackIndex;
    private float _curTime;

    public E2AttackState(float maxTime, float parringExistTime, float attack0Rot, Vector3 attack0AddPos, float attack1Rot, Vector3 attack1AddPos)
    {
        _maxTime = maxTime;
        _parringExistTime = parringExistTime;
        _attack0Rot = attack0Rot;
        _attack1Rot = attack1Rot;
        _attack0AddPos = attack0AddPos;
        _attack1AddPos = attack1AddPos;
    }

    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
        _curTime = 0f;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        //_randomAttackIndex = Random.Range(0, 2);
        float rot = _attack0Rot;
        Vector3 addPos = _attack0AddPos;   
        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);
    }

    public override void Execute(Enemy2 enemy)
    {
        _curTime += Time.deltaTime;

        if(_curTime>_maxTime)
        {            
            enemy.Animator.Play($"Attack", 0, 0);
            float rot = _attack1Rot;
            Vector3 addPos = _attack1AddPos;
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);
            _curTime = -10f;
        }

        if(enemy.StunHandler.IsStunned)
            enemy.ChangeState(Enemy2State.Stuned);

        if (enemy.DamageHandler.IsDamaged)
            enemy.AvoidHandler.GetDamagedWhileAttackState();
    }

    public override void FixedExecute(Enemy2 enemy)
    {
    }

    public override void Exit(Enemy2 enemy)
    {
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
