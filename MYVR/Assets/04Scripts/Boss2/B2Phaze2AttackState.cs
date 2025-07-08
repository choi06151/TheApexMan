using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2Phaze2AttackState : State<Boss2>
{
    private float _parringExistTime = 1f;
    private float _attackRot;
    private Vector3 _attackAddPos;

    private float _elapsedTime = 0f;
    private float _teleportDelay = 0.8f;
    private int _attackCount = 0;
    private int _maxAttacks = 3;

    private bool _hasExecutedCurrentAttack = false;

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("Phaze2AttackState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        _elapsedTime = 0f;
        _attackCount = 0;
        _hasExecutedCurrentAttack = false;

        enemy.Animator.SetTrigger("doPhaze2Attack");
        StartNextAttack(enemy);
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Boss2State.Stuned);
            return;
        }

        _elapsedTime += Time.deltaTime;

        if (!_hasExecutedCurrentAttack && _elapsedTime >= _teleportDelay)
        {
            TeleportAndFaceTarget(enemy);
            _hasExecutedCurrentAttack = true;
        }

        if (_hasExecutedCurrentAttack && _elapsedTime >= _teleportDelay + 0.3f) // 여유 시간 후 다음 공격
        {
            _attackCount++;
            if (_attackCount >= _maxAttacks)
            {
                enemy.ChangeState(Boss2State.AttackStance);
                return;
            }

            _elapsedTime = 0f;
            _hasExecutedCurrentAttack = false;

            StartNextAttack(enemy);
        }
    }

    private void StartNextAttack(Boss2 enemy)
    {
        // 회전 및 애니메이션
        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        // 패링 정보 랜덤
        _attackRot = Random.Range(0, 180);
        _attackAddPos = new Vector3(0, -0.7f, 0);

        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attackRot, _attackAddPos);
    }

    private void TeleportAndFaceTarget(Boss2 enemy)
    {
        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        Vector3 forward = enemy.transform.forward;
        Vector3 targetFront = enemy.Target.transform.position + forward * 4f;
        targetFront.y = enemy.transform.position.y;

        enemy.transform.position = targetFront;
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy) { }
}



//플레이어 관통 이동
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using System.Threading.Tasks;
//
//public class B2AttackState : State<Boss2>
//{
//    private float _parringExistTime = 1f;
//    private float _attackRot;
//    private Vector3 _attackAddPos;
//
//    private float _dashDuration = 0.2f;
//    private float _dashSpeed = 40f;
//
//    public B2AttackState() { }
//
//    public override void Enter(Boss2 enemy)
//    {
//        Debug.Log("AttackState");
//
//        enemy.NavMeshAgent.isStopped = true;
//        enemy.NavMeshAgent.velocity = Vector3.zero;
//        enemy.Animator.SetFloat("moveSpeed", 0f);
//
//        // 비동기로 대기 + 순간이동 + 패링 처리
//        enemy.Animator.SetTrigger("doAttack");
//        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attackRot, _attackAddPos
//);
//        _ = DelayTeleportAndAttack(enemy);
//    }
//
//    private async Task DelayTeleportAndAttack(Boss2 enemy)
//    {
//        if (enemy == null || enemy.Target == null) return;
//
//        await Task.Delay(300); // ✅ 0.3초 대기 (300ms)
//
//        // 플레이어 방향 바라보기
//        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
//        direction.y = 0f;
//        enemy.transform.rotation = Quaternion.LookRotation(direction);
//
//        // 플레이어 위치 기준 앞쪽 2.5m
//        Vector3 toPlayerDir = direction;
//        Vector3 targetFront = enemy.Target.transform.position + toPlayerDir * 2.5f;
//        targetFront.y = enemy.transform.position.y; // y 고정
//
//        enemy.transform.position = targetFront;
//    }
//
//
//
//    public override void Execute(Boss2 enemy)
//    {
//        // 애니메이션 이벤트에서 상태 전환하면 이곳은 비워둡니다
//    }
//
//    public override void FixedExecute(Boss2 enemy) { }
//
//    public override void Exit(Boss2 enemy) { }
//}

