using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6AttackState : State<Enemy6>
{
    private float _maxTime;
    private float _parringExistTime;
    private float _attack0Rot;
    private Vector3 _attack0AddPos;
    private float _attack2Rot;
    private Vector3 _attack2AddPos;
    private float _attack1FirstRot;
    private Vector3 _attack1FirstAddPos;
    private float _attack1SecondRot;
    private Vector3 _attack1SecondAddPos;
    private float _attack3FirstRot;
    private float _attack3SecondRot;
    private Vector3 _attack3FirstAddPos;
    private Vector3 _attack3SecondAddPos;

    private int _randomAttackIndex;
    private float _curTime;

    public E6AttackState(float maxTime, float parringExistTime, float attack0Rot, Vector3 attack0AddPos, float attack2Rot, Vector3 attack2AddPos,
                         float attack1FirstRot, Vector3 attack1FirstAddPos, float attack1SecondRot, Vector3 attack1SecondAddPos
        , float attack3FirstRot, float attack3SecondRot, Vector3 attack3FirstAddPos, Vector3 attack3SecondAddPos)
    {
        _maxTime = maxTime;
        _parringExistTime = parringExistTime;
        _attack0Rot = attack0Rot;
        _attack2Rot = attack2Rot;
        _attack0AddPos = attack0AddPos;
        _attack2AddPos = attack2AddPos;
        _attack1FirstRot = attack1FirstRot;
        _attack1SecondRot = attack1SecondRot;
        _attack1FirstAddPos = attack1FirstAddPos;
        _attack1SecondAddPos = attack1SecondAddPos;
        _attack3FirstRot = attack3FirstRot;
        _attack3SecondRot = attack3SecondRot;
        _attack3FirstAddPos = attack3FirstAddPos;
        _attack3SecondAddPos = attack3SecondAddPos;
    }

    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
        _curTime = 0f;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        _randomAttackIndex = Random.Range(0, 4); 

        float rot = 0;
        Vector3 addPos = Vector3.zero;

        if (_randomAttackIndex == 0)
        {
            rot = _attack0Rot;
            addPos = _attack0AddPos;
        }
        else if (_randomAttackIndex == 2)
        {
            rot = _attack2Rot;
            addPos = _attack2AddPos;
        }
        else if (_randomAttackIndex == 1)
        {
            rot = _attack1FirstRot;
            addPos = _attack1FirstAddPos;
        }
        else if(_randomAttackIndex == 3)
        {
            rot = _attack3FirstRot;
            addPos = _attack3FirstAddPos;
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);
            rot = _attack3SecondRot;
            addPos = _attack3SecondAddPos;
        }

        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);
    }

    public override void Execute(Enemy6 enemy)
    {
        _curTime += Time.deltaTime;

        if (_curTime > _maxTime)
        {
            if (_randomAttackIndex == 1)
            {
                // 1번 공격: 애니메이션 실행 후 2차 패링 생성
                enemy.Animator.Play("Attack1", 0, 0);
                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attack1SecondRot, _attack1SecondAddPos);
            }
            else
            {
                enemy.Animator.Play($"Attack{_randomAttackIndex}", 0, 0);
            }

            _curTime = -10f;
        }

        if (enemy.StunHandler.IsStunned)
            enemy.ChangeState(Enemy6State.Stuned);

        if (enemy.DamageHandler.IsDamaged)
            enemy.AvoidHandler.GetDamagedWhileAttackState();
    }

    public override void FixedExecute(Enemy6 enemy) { }

    public override void Exit(Enemy6 enemy)
    {
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
