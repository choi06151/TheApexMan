using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1RollState : State<Boss1>
{
    private float _elapsedTime;
    private const float _rollDuration = 4f;

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("B1RollState");

        // NavMesh 비활성화 (회전, 위치 둘 다)
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.speed = 0f;

        // 애니메이션 이동 준비
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.Animator.applyRootMotion = true;

        // 플레이어 기준 반대 부채꼴 방향으로 회전
        Vector3 toPlayer = (enemy.Target.transform.position - enemy.transform.position).normalized;
        toPlayer.y = 0f;
        if (toPlayer == Vector3.zero) toPlayer = enemy.transform.forward;

        float angle = Random.Range(120f, 240f);
        Quaternion rot = Quaternion.AngleAxis(angle, Vector3.up);
        Vector3 randomDir = rot * toPlayer;

        enemy.transform.rotation = Quaternion.LookRotation(randomDir);

        // 애니메이션 실행
        enemy.Animator.SetTrigger("doRoll");

        _elapsedTime = 0f;
    }

    public override void Execute(Boss1 enemy)
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= _rollDuration)
        {
            enemy.ChangeState(Boss1State.AttackStance);
        }
    }

    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy)
    {
        // RootMotion으로 이동한 위치를 NavMeshAgent에 동기화
        enemy.NavMeshAgent.Warp(enemy.transform.position);  // 현재 위치로 강제 이동

        // RootMotion 비활성화 및 NavMesh 원복
        enemy.Animator.applyRootMotion = false;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.updatePosition = true;
    }

}
