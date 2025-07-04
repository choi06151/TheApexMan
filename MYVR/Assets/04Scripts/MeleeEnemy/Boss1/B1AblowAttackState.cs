using System.Collections.Generic;
using UnityEngine;

public class B1AlbowAttackState : State<Boss1>
{
    private float _parringExistTime = 1f;
    private float _curTime;

    private bool _hasPlayedAnim;

    private int _paringIndex;
    private List<float> _paringTimes = new List<float> {
        0f, 0.45f, 0.9f, 1.3f, 1.8f, 2.6f, 3.3f, 4.5f
    };

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("AlbowAttackState");
        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.Animator.applyRootMotion = true;

        _curTime = 0f;
        _paringIndex = 0;
        _hasPlayedAnim = false;

        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);
    }

    public override void Execute(Boss1 enemy)
    {
        _curTime += Time.deltaTime;

        // 0.5초 후 애니메이션 트리거 실행
        if (!_hasPlayedAnim && _curTime >= 0.5f)
        {
            enemy.Animator.SetTrigger("doAlbowAttack");
            _hasPlayedAnim = true;
        }

        // 패링 순차 생성
        if (_paringIndex < _paringTimes.Count && _curTime >= _paringTimes[_paringIndex])
        {
            float rot = 0f;
            Vector3 addPos = Vector3.zero;

            ParingMaker.instance.SpawnCircleParing(_parringExistTime, enemy.gameObject, rot, addPos);
            _paringIndex++;
        }

        // 상태 전환
        if (_curTime >= 5.85f)
        {
            enemy.ChangeState(Boss1State.AttackStance);
        }

        if (enemy.StunHandler.IsStunned)
            enemy.ChangeState(Boss1State.Stuned);

        if (enemy.DamageHandler.IsDamaged)
            enemy.AvoidHandler.GetDamagedWhileAttackState();
    }

    public override void Exit(Boss1 enemy)
    {
        enemy.Animator.applyRootMotion = false;

        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }

    public override void FixedExecute(Boss1 enemy) { }
}

