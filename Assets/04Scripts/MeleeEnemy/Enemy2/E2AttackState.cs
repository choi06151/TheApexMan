using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2AttackState : State<Enemy2>
{
    private float _maxTime;
    private float _parringExistTime;
    private float _attack0Rot;
    private Vector3 _attack0AddPos;
    private float _attack1Rot;
    private Vector3 _attack1AddPos;

    private float _curTime;
    private float _animMoveSpeed = 0f;

    private enum Step { StartParing, WaitBeforeAttack, Attack, Done }
    private Step _step = Step.StartParing;

    public E2AttackState(
        float maxTime,
        float parringExistTime,
        float attack0Rot,
        Vector3 attack0AddPos,
        float attack1Rot,
        Vector3 attack1AddPos)
    {
        _maxTime = maxTime;
        _parringExistTime = parringExistTime;
        _attack0Rot = attack0Rot;
        _attack0AddPos = attack0AddPos;
        _attack1Rot = attack1Rot;
        _attack1AddPos = attack1AddPos;
    }

    public override void Enter(Enemy2 enemy)
    {
        Debug.Log("E2AttackState Enter");

        enemy.StunHandler.StopStun();
        enemy.SoundHandler.StopBGM();

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0f;
        enemy.NavMeshAgent.velocity = Vector3.zero;

        _animMoveSpeed = enemy.Animator.GetFloat("moveSpeed");

        _curTime = 0f;
        _step = Step.WaitBeforeAttack;

        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attack0Rot, _attack0AddPos);
    }

    public override void Execute(Enemy2 enemy)
    {
        if (enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy2State.Stuned);
            return;
        }

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileAttackState();
            if (enemy.AvoidHandler.IsAvoid)
                return;
            else
                enemy.ChangeState(Enemy2State.Damaged);
            return;
        }

        _curTime += Time.deltaTime;

        switch (_step)
        {
            case Step.WaitBeforeAttack:
                LookAtTarget(enemy);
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

    public override void FixedExecute(Enemy2 enemy) { }

    public override void Exit(Enemy2 enemy)
    {
        enemy.JudgeAttackHandler.ResetIsAttacking();
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }

    private void LookAtTarget(Enemy2 enemy)
    {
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
    }

    private void HandleWaitBeforeAttack(Enemy2 enemy)
    {
        _animMoveSpeed = Mathf.Lerp(_animMoveSpeed, 0f, Time.deltaTime * 8f); 
        enemy.Animator.SetFloat("moveSpeed", _animMoveSpeed);

        if (_curTime > _maxTime)
        {
            _step = Step.Attack;
            _curTime = 0f;

            enemy.Animator.SetFloat("moveSpeed", 0f); 
            enemy.Animator.SetTrigger("doAttack");

            enemy.SoundHandler.PlayAttackSound();
            ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attack1Rot, _attack1AddPos);
        }
    }
    private void HandleAttack(Enemy2 enemy)
    {
        _step = Step.Done;
        // 공격 후 대기 상태나 후속 처리 필요 시 여기에 추가
    }

    private void HandleDone(Enemy2 enemy)
    {
        // 아무 것도 하지 않음. 필요하면 상태 전환 추가
    }
}
