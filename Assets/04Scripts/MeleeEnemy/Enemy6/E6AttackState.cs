using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6AttackState : State<Enemy6>
{
    private float _maxTime;
    private float _parringExistTime;

    private float _attack0Rot;
    private Vector3 _attack0AddPos;

    private float _attack1FirstRot;
    private Vector3 _attack1FirstAddPos;
    private float _attack1SecondRot;
    private Vector3 _attack1SecondAddPos;

    private float _attack2Rot;
    private Vector3 _attack2AddPos;

    private int _randomAttackIndex;
    private float _curTime;

    private float _animMoveSpeed = 0f;

    private enum Step { WaitBeforeAttack, Attack, Done }
    private Step _step = Step.WaitBeforeAttack;

    public E6AttackState(
        float maxTime,
        float parringExistTime,
        float attack0Rot, Vector3 attack0AddPos,
        float attack1FirstRot, Vector3 attack1FirstAddPos,
        float attack1SecondRot, Vector3 attack1SecondAddPos,
        float attack2Rot, Vector3 attack2AddPos
    )
    {
        _maxTime = maxTime;
        _parringExistTime = parringExistTime;
        _attack0Rot = attack0Rot;
        _attack0AddPos = attack0AddPos;
        _attack1FirstRot = attack1FirstRot;
        _attack1FirstAddPos = attack1FirstAddPos;
        _attack1SecondRot = attack1SecondRot;
        _attack1SecondAddPos = attack1SecondAddPos;
        _attack2Rot = attack2Rot;
        _attack2AddPos = attack2AddPos;
    }

    public override void Enter(Enemy6 enemy)
    {
        Debug.Log("E6 AttackState");

        enemy.StunHandler.StopStun();
        enemy.SoundHandler.StopBGM();

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        _animMoveSpeed = enemy.Animator.GetFloat("moveSpeed");

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position);
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir.normalized);
            enemy.transform.rotation = Quaternion.Slerp(
                enemy.transform.rotation,
                targetRot,
                Time.deltaTime * 5f
            );
        }

        _randomAttackIndex = Random.Range(0, 3);
        enemy.Animator.SetFloat("attackIndex", _randomAttackIndex);

        if (_randomAttackIndex == 0)
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attack0Rot, _attack0AddPos);
        else if (_randomAttackIndex == 1)
        {
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attack1FirstRot, _attack1FirstAddPos);
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attack1SecondRot, _attack1SecondAddPos);
        }
        else if(_randomAttackIndex == 2)
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attack2Rot, _attack2AddPos);

        _curTime = 0f;
        _step = Step.WaitBeforeAttack;
    }

    public override void Execute(Enemy6 enemy)
    {
        if (enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy6State.Stuned);
            return;
        }

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileAttackState();
            if (enemy.AvoidHandler.IsAvoid)
                return;
            else
                enemy.ChangeState(Enemy6State.Damaged);
            return;
        }

        _curTime += Time.deltaTime;

        switch (_step)
        {
            case Step.WaitBeforeAttack:
                HandleWaitBeforeAttack(enemy);
                break;
            case Step.Attack:
                HandleAttack(enemy);
                break;
            case Step.Done:
                HandleDone(enemy);
                break;
        }
    }

    public override void FixedExecute(Enemy6 enemy) { }

    public override void Exit(Enemy6 enemy)
    {
        enemy.JudgeAttackHandler.ResetIsAttacking();
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }

    private void HandleWaitBeforeAttack(Enemy6 enemy)
    {
        _animMoveSpeed = Mathf.Lerp(_animMoveSpeed, 0f, Time.deltaTime * 8f);
        enemy.Animator.SetFloat("moveSpeed", _animMoveSpeed);

        if (_curTime > _maxTime)
        {
            _step = Step.Attack;
            _curTime = 0f;

            enemy.SoundHandler.PlayAttackSound(_randomAttackIndex);
            enemy.Animator.SetFloat("moveSpeed", 0f);
            enemy.Animator.SetTrigger("doAttack");         
        }
    }

    private void HandleAttack(Enemy6 enemy)
    {
        _step = Step.Done;
        // 애니메이션 이벤트나 후속 로직 필요 시 추가 가능
    }

    private void HandleDone(Enemy6 enemy)
    {
        // 다음 상태 전이 준비나 후처리
    }
}
