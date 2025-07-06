using System.Collections.Generic;
using UnityEngine;

public class B1Phaze2AlbowAttackState : State<Boss1>
{
    private float[] _attackRots;
    private Vector3[] _attackAddPos;
    private float[] _parringTimes;
    private float _parringExistTime;
    private float _curTime;
    private int _paringIndex;

    public B1Phaze2AlbowAttackState(float[] attackRots,Vector3[] attackAddPos,float[] parringTimes,float parringExistTime)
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
        //enemy.Animator.applyRootMotion = true;

        _curTime = 0f;
        _paringIndex = 0;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        enemy.Animator.SetTrigger("doAlbowAttack");
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        if (_paringIndex < _parringTimes.Length && _curTime >= _parringTimes[_paringIndex])
        {
            float rot = (_paringIndex < _attackRots.Length) ? _attackRots[_paringIndex] : 0f;
            Vector3 addPos = (_paringIndex < _attackAddPos.Length) ? _attackAddPos[_paringIndex] : Vector3.zero;

            if (_paringIndex == 0 || _paringIndex == 6 || _paringIndex == 7)
            {
                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, rot, addPos);
            }
            else
            {
                ParingMaker.instance.SpawnCircleParing(_parringExistTime, enemy.gameObject, rot, addPos);
            }

            _paringIndex++;
        }

        if (_curTime >= 5.85f)
        {
            enemy.ChangeState(Boss1State.Phaze2AttackStance);
        }

        if (enemy.StunHandler.IsStunned)
            enemy.ChangeState(Boss1State.Stuned);

        if (enemy.DamageHandler.IsDamaged)
            enemy.AvoidHandler.GetDamagedWhileAttackState();
    }

    public override void Exit(Boss1 enemy)
    {
        //enemy.Animator.applyRootMotion = false;

        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }

    public override void FixedExecute(Boss1 enemy) { }
}
