using System.Collections;
using UnityEngine;

public class E3WalkState : State<Enemy3>
{
    float customFlyingY = 3f;

    float zigzagAmplitude = 3.0f;
    float zigzagFrequency = 2.0f;

    float maxRollAngle = 20f;
    float pitchAngle = 30f;

    float currentZAngle = 0f;
    float currentXAngle = 30f;
    float yAngle = 0f;

    float preTurnDelay = 0.1f;

    bool slowMode = false;
    float slowSpeed = 0.1f;
    float normalSpeed = 5f;

    float damping = 2.5f; // 감쇠 계수

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("Enter WalkState");

        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = normalSpeed;

        slowMode = false;
        currentZAngle = 0f;
        currentXAngle = pitchAngle;
    }

    public override void Execute(Enemy3 enemy)
    {
        if (enemy.Target == null) return;

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);
        if (distance <= enemy.moveToAttackStanceDistance)
        {
            slowMode = true;
        }

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;

        float time = Time.time;
        float currentWave = Mathf.Sin(time * zigzagFrequency);
        float futureWave = Mathf.Sin((time + preTurnDelay) * zigzagFrequency);

        Vector3 offset = right * currentWave * zigzagAmplitude;
        Vector3 basePos = enemy.NavMeshAgent.nextPosition;
        basePos.y = customFlyingY;
        enemy.transform.position = basePos + offset;

        if (dir != Vector3.zero)
        {
            yAngle = Quaternion.LookRotation(dir).eulerAngles.y;
        }

        if (slowMode)
        {
            currentXAngle *= Mathf.Exp(-Time.deltaTime * damping);
            currentZAngle *= Mathf.Exp(-Time.deltaTime * damping);

            if (Mathf.Abs(currentXAngle) < 1f && Mathf.Abs(currentZAngle) < 1f)
            {
                enemy.ChangeState(Enemy3State.MoveDownBeforeAttackStance);
                return;
            }
        }
        else
        {
            currentXAngle = pitchAngle;
            float futureRoll = Mathf.Sign(futureWave) * maxRollAngle;
            currentZAngle = Mathf.LerpAngle(currentZAngle, futureRoll, Time.deltaTime * 5f);
        }

        Vector3 finalEuler = new Vector3(currentXAngle, yAngle, currentZAngle);
        enemy.transform.localEulerAngles = finalEuler;

        float targetSpeed = slowMode ? slowSpeed : normalSpeed;
        enemy.NavMeshAgent.speed = Mathf.MoveTowards(enemy.NavMeshAgent.speed, targetSpeed, Time.deltaTime * 5f);

        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
        Vector3 nextPos = enemy.NavMeshAgent.nextPosition;
        nextPos.y = customFlyingY;
        enemy.transform.position = nextPos + offset;
    }

    public override void FixedExecute(Enemy3 enemy) { }

    public override void Exit(Enemy3 enemy)
    {
        //enemy.NavMeshAgent.updatePosition = true;
        //enemy.NavMeshAgent.updateRotation = true;
    }
}


