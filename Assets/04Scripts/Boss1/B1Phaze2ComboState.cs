using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2ComboState : State<Boss1>
{
    private enum Step
    {
        Wait,
        ComboAttack,
        Done
    }

    private Step _step = Step.Wait;

    private float _parringExistTime = 1f;
    private float[] _attackRots;
    private Vector3[] _attackAddPositions;
    private float[] _attackTimes;

    private float _curTime;
    private int _attackIndex;
    private bool _hasResetAvoid = false;
    private bool _attacked;

    public B1Phaze2ComboState(
        float[] attackRots,
        Vector3[] attackAddPositions,
        float[] attackTimes,
        float parringExistTime = 1f)
    {
        _attackRots = attackRots;
        _attackAddPositions = attackAddPositions;
        _attackTimes = attackTimes;
        _parringExistTime = parringExistTime;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("ComboAttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.AvoidHandler.SetIsAvoidTrue();

        _curTime = 0f;
        _attackIndex = 0;
        _attacked = false;
        _hasResetAvoid = false;
        _step = Step.Wait;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (!_hasResetAvoid && _curTime >= 2.06)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            _hasResetAvoid = true;
        }

        if (_curTime > 2.06 && _curTime < 4.5f && enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss1State.Damaged);
            return;
        }

        switch (_step)
        {
            case Step.Wait:
                StepWait(enemy);
                break;

            case Step.ComboAttack:
                StepComboAttack(enemy);
                break;

            case Step.Done:
                enemy.ChangeState(Boss1State.Phaze2AttackStance);
                break;
        }
    }

    private void StepWait(Boss1 enemy)
    {
        _step = Step.ComboAttack;
    }

    private void StepComboAttack(Boss1 enemy)
    {
        if (!_attacked && _attackTimes.Length > 0 && _curTime >= 0.5f)
        {
            enemy.Animator.SetTrigger("doComboAttack");
            _attacked = true;
        }

        while (_attackIndex < _attackTimes.Length && _curTime >= _attackTimes[_attackIndex])
        {
            float rot = (_attackIndex < _attackRots.Length) ? _attackRots[_attackIndex] : 0f;
            Vector3 addPos = (_attackIndex < _attackAddPositions.Length) ? _attackAddPositions[_attackIndex] : Vector3.zero;

            enemy.SoundHandler.PlayerComboSound();
            ParingMaker.instance.SpawnCircleParing(_parringExistTime, enemy.gameObject, rot, addPos);
            _attackIndex++;
        }

        if (_curTime >= 4.5f)
        {
            _step = Step.Done;
        }
    }

    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy) 
    {
        enemy.JudgeAttackHandler.ResetIsAttacking();
    }
}
