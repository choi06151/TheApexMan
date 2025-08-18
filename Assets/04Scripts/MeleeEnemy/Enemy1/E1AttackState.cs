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

    private float _curTime;
    private int _randomAttackIndex;
    private float _animMoveSpeed = 0f;

    private enum Step { WaitBeforeAttack, Attack, Done }
    private Step _step = Step.WaitBeforeAttack;

    public E1AttackState(
        float maxTime,
        float parringExistTime,
        float attack0Rot,
        Vector3 attack0AddPos,
        float attack1Rot,
        Vector3 attack1AddPos
    )
    {
        _maxTime = maxTime;
        _parringExistTime = parringExistTime;
        _attack0Rot = attack0Rot;
        _attack0AddPos = attack0AddPos;
        _attack1Rot = attack1Rot;
        _attack1AddPos = attack1AddPos;
    }

    public override void Enter(Enemy1 enemy)
    {
        Debug.Log("AttackState");

        enemy.StunHandler.StopStun();
        SoundController.Instance.StopOn(enemy.BGM);

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;

        _animMoveSpeed = enemy.Animator.GetFloat("moveSpeed");

        _randomAttackIndex = Random.Range(0, 2);
        enemy.Animator.SetFloat("attackIndex", _randomAttackIndex);

        float rot = (_randomAttackIndex == 0) ? _attack0Rot : _attack1Rot;
        Vector3 addPos = (_randomAttackIndex == 0) ? _attack0AddPos : _attack1AddPos;
        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);

        _curTime = 0f;
        _step = Step.WaitBeforeAttack;
    }

    public override void Execute(Enemy1 enemy)
    {
        if (enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Enemy1State.Stuned);
            return;
        }

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.AvoidHandler.GetDamagedWhileAttackState();
            if (enemy.AvoidHandler.IsAvoid)
                return;
            else
                enemy.ChangeState(Enemy1State.Damaged);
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

    public override void FixedExecute(Enemy1 enemy) { }

    public override void Exit(Enemy1 enemy)
    {
        enemy.JudgeAttackHandler.ResetIsAttacking();
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }

    private void LookAtTarget(Enemy1 enemy)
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

    private void HandleWaitBeforeAttack(Enemy1 enemy)
    {
        _animMoveSpeed = Mathf.Lerp(_animMoveSpeed, 0f, Time.deltaTime * 8f);
        enemy.Animator.SetFloat("moveSpeed", _animMoveSpeed);

        if (_curTime > _maxTime)
        {
            _step = Step.Attack;
            _curTime = 0f;

            SoundController.Instance.PlaySFXOn(enemy.SFX, $"E1Attack{_randomAttackIndex}");
            enemy.Animator.SetFloat("moveSpeed", 0f);
            enemy.Animator.SetTrigger("doAttack");         
        }
    }

    private void HandleAttack(Enemy1 enemy)
    {
        _step = Step.Done;
        // 애니메이션 이벤트나 후속 로직 필요 시 추가 가능
    }

    private void HandleDone(Enemy1 enemy)
    {
        // 다음 상태 전이 준비나 후처리 추가 가능
    }
}
