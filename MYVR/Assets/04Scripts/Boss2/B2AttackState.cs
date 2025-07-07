using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading.Tasks;

public class B2AttackState : State<Boss2>
{
    private float _parringExistTime = 1f;
    private float _attackRot;
    private Vector3 _attackAddPos;

    private float _dashDuration = 0.75f;
    private float _dashSpeed = 40f;

    public B2AttackState() { }

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("AttackState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        // 플레이어 방향 바라보기
        Vector3 direction = (enemy.Target.transform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(direction);

        // 고속 돌진 실행
        DoDashAndAttack(enemy);
        enemy.Animator.SetTrigger("doAttack");
    }

    private async void DoDashAndAttack(Boss2 enemy)
    {
        if (enemy == null || enemy.Target == null) return;

        Vector3 startPos = enemy.transform.position;

        // 플레이어 위치에서 뒤로 2.5m 떨어진 위치 계산
        Vector3 toEnemyDir = (enemy.transform.position - enemy.Target.transform.position).normalized;
        toEnemyDir.y = 0f;
        Vector3 endPos = enemy.Target.transform.position + toEnemyDir * 2.5f;

        // y값 고정 (공중 튀는 문제 해결)
        endPos.y = startPos.y;

        float elapsed = 0f;

        while (elapsed < _dashDuration)
        {
            if (enemy == null) return;

            float t = elapsed / _dashDuration;
            enemy.transform.position = Vector3.Lerp(startPos, endPos, t);

            elapsed += Time.deltaTime;
            await Task.Yield();
        }

        enemy.transform.position = endPos;

        // 패링 생성
        ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attackRot, _attackAddPos);
    }


    public override void Execute(Boss2 enemy)
    {
        // 애니메이션 이벤트에서 상태 전환하면 이곳은 비워둡니다
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy) { }
}

