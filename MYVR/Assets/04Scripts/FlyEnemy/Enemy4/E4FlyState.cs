using System.Collections;
using UnityEngine;

public class E4FlyState : State<Enemy4>
{
    float flyingHeight = 3f;

    float currentPitchAngle = 0f;
    float startPitchAngle = 0f;
    float targetLookPitchAngle = 0f;

    float pitchLerpDuration = 1f;
    float pitchLerpTimer = 0f;

    float rotationDamping = 5f;
    float yAngle = 0f;

    bool slowApproach = false;

    float normalSpeed = 2f;
    float slowSpeed = 0.1f;

    public override void Enter(Enemy4 enemy)
    {
        Debug.Log("Enter E4FlyState");

        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = normalSpeed;

        currentPitchAngle = 30f;
        startPitchAngle = currentPitchAngle;
        pitchLerpTimer = 0f;

        slowApproach = false;
    }

    public override void Execute(Enemy4 enemy)
    {
        if (enemy.Target == null) return;

        // 거리 계산
        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);
        if (distance <= enemy.moveToAttackStanceDistance)
        {
            if (!slowApproach)
            {
                slowApproach = true;

                startPitchAngle = currentPitchAngle;

                Vector3 toTarget = (enemy.Target.transform.position - enemy.transform.position).normalized;
                Quaternion lookRot = Quaternion.LookRotation(toTarget);
                targetLookPitchAngle = lookRot.eulerAngles.x;

                pitchLerpTimer = 0f;
            }
        }

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        if (dir != Vector3.zero)
        {
            yAngle = Quaternion.LookRotation(dir).eulerAngles.y;
        }

        if (slowApproach)
        {
            pitchLerpTimer += Time.deltaTime;
            float t = Mathf.Clamp01(pitchLerpTimer / pitchLerpDuration);
            currentPitchAngle = Mathf.LerpAngle(startPitchAngle, targetLookPitchAngle, t);
        }

        enemy.transform.localEulerAngles = new Vector3(currentPitchAngle, yAngle, 0f);

        float targetSpeed = slowApproach ? slowSpeed : normalSpeed;
        enemy.NavMeshAgent.speed = Mathf.MoveTowards(enemy.NavMeshAgent.speed, targetSpeed, Time.deltaTime * 5f);

        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        Vector3 nextPos = enemy.NavMeshAgent.nextPosition;
        nextPos.y = flyingHeight;
        enemy.transform.position = nextPos;

        if (slowApproach && pitchLerpTimer >= pitchLerpDuration)
        {
            enemy.ChangeState(Enemy4State.VibrateBeforeAttack);
        }
    }

    public override void FixedExecute(Enemy4 enemy) { }

    public override void Exit(Enemy4 enemy) { }
}



