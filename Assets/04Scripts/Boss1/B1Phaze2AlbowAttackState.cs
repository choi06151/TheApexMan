using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2AlbowAttackState : State<Boss1>
{
    private enum Step
    {
        Wait,
        Attack,
        Done
    }

    private Step _step = Step.Wait;

    private float[] _attackRots;
    private Vector3[] _attackAddPos;
    private float[] _parringTimes;
    private float _parringExistTime;

    private float _curTime;
    private int _paringIndex;
    private bool _hasResetAvoid = false;
    private bool _attacked = false;

    public B1Phaze2AlbowAttackState(
        float[] attackRots,
        Vector3[] attackAddPos,
        float[] parringTimes,
        float parringExistTime)
    {
        _attackRots = attackRots;
        _attackAddPos = attackAddPos;
        _parringTimes = parringTimes;
        _parringExistTime = parringExistTime;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("AlbowAttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.AvoidHandler.SetIsAvoidTrue();

        _curTime = 0f;
        _paringIndex = 0;
        _hasResetAvoid = false;
        _attacked = false;
        _step = Step.Wait;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (!_hasResetAvoid && _curTime >= 5f)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            _hasResetAvoid = true;
        }

        if (_curTime > 5f && _curTime < 7f && enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss1State.Damaged);
            return;
        }

        switch (_step)
        {
            case Step.Wait:
                StepWait(enemy);
                break;
            case Step.Attack:
                StepAttack(enemy);
                break;
            case Step.Done:
                enemy.ChangeState(Boss1State.Phaze2AttackStance);
                break;
        }
    }

    private void StepWait(Boss1 enemy)
    {
        _step = Step.Attack;
    }

    private void StepAttack(Boss1 enemy)
    {
        if (!_attacked && _parringTimes.Length > 0 && _curTime >= 0.5f)
        {
            enemy.Animator.SetTrigger("doAlbowAttack");
            _attacked = true;
        }

        while (_paringIndex < _parringTimes.Length && _curTime >= _parringTimes[_paringIndex])
        {
            float rot = (_paringIndex < _attackRots.Length) ? _attackRots[_paringIndex] : 0f;
            Vector3 addPos = (_paringIndex < _attackAddPos.Length) ? _attackAddPos[_paringIndex] : Vector3.zero;

            if (_paringIndex == 0 || _paringIndex == 8 || _paringIndex == 9)
            {
                enemy.SoundHandler.PlayerAlbowComboSound();
                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);
            }
            else
            {
                enemy.SoundHandler.PlayerComboSound();
                ParingMaker.instance.SpawnCircleParing(_parringExistTime, enemy.gameObject, rot, addPos);
            }

            _paringIndex++;
        }

        if (_paringIndex >= _parringTimes.Length && _curTime >= 7f)
        {
            _step = Step.Done;
        }
    }

    public override void Exit(Boss1 enemy) 
    {
        enemy.JudgeAttackHandler.ResetIsAttacking();
    }

    public override void FixedExecute(Boss1 enemy) { }
}
