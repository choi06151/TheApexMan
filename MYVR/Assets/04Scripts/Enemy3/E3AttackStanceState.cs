using System.Collections;
using UnityEngine;

public class E3AttackStanceState : State<Enemy3>
{
    float orbitRadius;
    float orbitSpeed = 50f;

    float heightAmplitude = 0.5f;
    float heightFrequency = 2f;

    float maxRollAngle = 25f;
    float maxPitchAngle = 15f;

    float currentAngle = 0f;
    float orbitTimer = 0f;
    float orbitDuration = 3f;

    float baseHeight;

    float enterLerpTime = 1f;
    float exitLerpTime = 1f;

    float motionWeight = 0f;

    Vector3 initialPosition;
    Quaternion initialRotation;

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("Enter AttackStanceState");

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;

        orbitRadius = Random.Range(5f, 8f);
        currentAngle = GetInitialAngle(enemy);
        orbitTimer = 0f;

        baseHeight = enemy.transform.position.y;
        motionWeight = 0f;

        initialPosition = enemy.transform.position;
        initialRotation = enemy.transform.rotation;
    }

    public override void Execute(Enemy3 enemy)
    {
        if (enemy.Target == null) return;

        orbitTimer += Time.deltaTime;
        float t = orbitTimer / orbitDuration;

        // 모션 가중치 계산
        if (t < enterLerpTime)
            motionWeight = Mathf.SmoothStep(0f, 1f, t / enterLerpTime);
        else if (t > orbitDuration - exitLerpTime)
            motionWeight = Mathf.SmoothStep(1f, 0f, (t - (orbitDuration - exitLerpTime)) / exitLerpTime);
        else
            motionWeight = 1f;

        if (orbitTimer >= orbitDuration)
        {
            enemy.ChangeState(Enemy3State.Attack);
            return;
        }

        currentAngle += orbitSpeed * Time.deltaTime;
        if (currentAngle >= 360f) currentAngle -= 360f;

        float time = Time.time;

        Vector3 targetPos = enemy.Target.transform.position;
        float rad = currentAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad)) * orbitRadius;

        float currentY = enemy.transform.position.y;
        float upAmp = heightAmplitude;
        float downAmp = heightAmplitude;

        if (currentY <= 4f) { upAmp = 0.7f; downAmp = 0.3f; }
        else if (currentY >= 6f) { upAmp = 0.3f; downAmp = 0.7f; }

        float wave = Mathf.Sin(time * heightFrequency);
        float yWave = wave >= 0 ? wave * upAmp : wave * downAmp;
        float height = baseHeight + yWave;

        Vector3 targetOrbitPos = targetPos + offset;
        targetOrbitPos.y = height;

        // 위치 보간
        enemy.transform.position = Vector3.Lerp(initialPosition, targetOrbitPos, motionWeight);

        Quaternion lookRot = Quaternion.LookRotation(targetPos - targetOrbitPos);

        float pitch = Mathf.Lerp(0f, Mathf.Lerp(-maxPitchAngle, maxPitchAngle, (yWave + downAmp) / (upAmp + downAmp)), motionWeight);
        float roll = Mathf.Cos(time * 2f) * maxRollAngle * motionWeight;

        Quaternion targetRot = Quaternion.Euler(pitch, lookRot.eulerAngles.y, roll);

        // 회전 보간
        enemy.transform.rotation = Quaternion.Slerp(initialRotation, targetRot, motionWeight);
    }

    public override void FixedExecute(Enemy3 enemy) { }

    public override void Exit(Enemy3 enemy)
    {
        // 상태 종료 시 따로 처리 필요 없음
    }

    private float GetInitialAngle(Enemy3 enemy)
    {
        Vector3 dir = (enemy.transform.position - enemy.Target.transform.position).normalized;
        return Mathf.Atan2(dir.z, dir.x) * Mathf.Rad2Deg;
    }
}