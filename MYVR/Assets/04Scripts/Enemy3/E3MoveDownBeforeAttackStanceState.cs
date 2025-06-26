using System.Collections;
using UnityEngine;

public class E3MoveDownBeforeAttackStanceState : State<Enemy3>
{
    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("E3MoveDownBeforeAttackStanceState");

        enemy.StartCoroutine(RotateXZThenMoveDown(enemy));
    }

    public override void Execute(Enemy3 enemy) { }
    public override void FixedExecute(Enemy3 enemy) { }

    public override void Exit(Enemy3 enemy)
    {
        //enemy.NavMeshAgent.updatePosition = true;
        //enemy.NavMeshAgent.updateRotation = true;
        //enemy.NavMeshAgent.isStopped = false;
    }

    private IEnumerator RotateXZThenMoveDown(Enemy3 enemy)
    {
        float moveDuration = 1f;
        float moveElapsed = 0f;
        Vector3 startPos = enemy.transform.position;
        Vector3 targetPos = new Vector3(startPos.x, startPos.y - 2f, startPos.z);

        while (moveElapsed < moveDuration)
        {
            float t = moveElapsed / moveDuration;
            float newY = Mathf.Lerp(startPos.y, targetPos.y, t);
            enemy.transform.position = new Vector3(startPos.x, newY, startPos.z);

            // y 회전 유지
            Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
            float yAngle = Quaternion.LookRotation(dir).eulerAngles.y;
            enemy.transform.localRotation = Quaternion.Euler(0f, yAngle, 0f);

            moveElapsed += Time.deltaTime;
            yield return null;
        }

        enemy.transform.position = targetPos;

        Vector3 finalDir2 = (enemy.Target.transform.position - enemy.transform.position).normalized;
        float finalY2 = Quaternion.LookRotation(finalDir2).eulerAngles.y;
        enemy.transform.localRotation = Quaternion.Euler(0f, finalY2, 0f);

        enemy.ChangeState(Enemy3State.AttackStance);
    }
}

