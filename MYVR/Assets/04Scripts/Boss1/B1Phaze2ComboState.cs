using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2ComboState : State<Boss1>
{
    private float _parringExistTime = 1f;

    private float[] _attackRots;
    private Vector3[] _attackAddPositions;
    private float[] _attackTimes;

    private float _curTime;
    private int _attackIndex;
    private bool _hasResetAvoid = false;
    public B1Phaze2ComboState(float[] attackRots, Vector3[] attackAddPositions, float[] attackTimes, float parringExistTime = 1f)
    {
        _attackRots = attackRots;
        _attackAddPositions = attackAddPositions;
        _attackTimes = attackTimes;
        _parringExistTime = parringExistTime;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("AttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.AvoidHandler.SetIsAvoidTrue();

        _curTime = 0f;
        _attackIndex = 0;
        _hasResetAvoid = false;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        enemy.Animator.SetTrigger("doComboAttack");
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (!_hasResetAvoid && _curTime >= 2.06f)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            _hasResetAvoid = true;
        }

        if (_attackIndex < _attackTimes.Length && _curTime >= _attackTimes[_attackIndex])
        {
            float rot = (_attackIndex < _attackRots.Length) ? _attackRots[_attackIndex] : 0f;
            Vector3 addPos = (_attackIndex < _attackAddPositions.Length) ? _attackAddPositions[_attackIndex] : Vector3.zero;

            ParingMaker.instance.SpawnCircleParing(_parringExistTime, enemy.gameObject, rot, addPos);
            _attackIndex++;
        }

        if (_curTime > 2.06f && _curTime < 4f)
        {
            if (enemy.DamageHandler.IsDamaged)
            {
                enemy.ChangeState(Boss1State.Phaze2Damaged);
                return;
            }
        }

        if (_curTime >= 4f)
        {
            enemy.ChangeState(Boss1State.Phaze2AttackStance);
            return;
        }
    }



    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy)
    {
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
