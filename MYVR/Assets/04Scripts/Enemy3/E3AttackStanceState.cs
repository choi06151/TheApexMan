using System.Collections;
using UnityEngine;

public class E3AttackStanceState : State<Enemy3>
{
    float orbitRadius;
    float orbitSpeed = 50f;
    int orbitDirection = 1;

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

    bool isSlowingDown = false;
    float slowdownDuration = 1.5f;
    float slowdownTimer = 0f;

    Vector3 slowdownStartPos;
    Quaternion slowdownStartRot;

    int orbitRepeatCount;
    int currentOrbitIndex;

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("Enter AttackStanceState");

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;

        orbitRadius = Random.Range(5f, 8f);
        orbitRepeatCount = Random.Range(2, 6);
        currentOrbitIndex = 0;

        currentAngle = GetInitialAngle(enemy);
        baseHeight = enemy.transform.position.y;

        StartNewOrbit(enemy);
    }

    private void StartNewOrbit(Enemy3 enemy)
    {
        orbitDuration = Random.Range(2.5f, 4.5f);
        orbitDirection = Random.value < 0.5f ? 1 : -1;

        orbitTimer = 0f;
        motionWeight = 0f;

        initialPosition = enemy.transform.position;
        initialRotation = enemy.transform.rotation;

        isSlowingDown = false;
        slowdownTimer = 0f;
    }

    public override void Execute(Enemy3 enemy)
    {
        if (enemy.Target == null) return;

        float deltaTime = Time.deltaTime;
        float time = Time.time;

        orbitTimer += deltaTime;

        if (!isSlowingDown && orbitTimer >= orbitDuration)
        {
            isSlowingDown = true;
            slowdownTimer = 0f;

            slowdownStartPos = enemy.transform.position;
            slowdownStartRot = enemy.transform.rotation;
        }

        float t = orbitTimer / orbitDuration;

        if (!isSlowingDown)
        {
            if (t < enterLerpTime)
                motionWeight = Mathf.SmoothStep(0f, 1f, t / enterLerpTime);
            else if (t > orbitDuration - exitLerpTime)
                motionWeight = Mathf.SmoothStep(1f, 0f, (t - (orbitDuration - exitLerpTime)) / exitLerpTime);
            else
                motionWeight = 1f;
        }
        else
        {
            slowdownTimer += deltaTime;
            float slowT = Mathf.Clamp01(slowdownTimer / slowdownDuration);
            motionWeight = Mathf.SmoothStep(1f, 0f, slowT);

            if (slowT >= 1f)
            {
                currentOrbitIndex++;

                if (currentOrbitIndex >= orbitRepeatCount)
                {
                    enemy.ChangeState(Enemy3State.Attack);
                    return;
                }
                else
                {
                    StartNewOrbit(enemy);
                    return;
                }
            }
        }

        currentAngle += orbitSpeed * deltaTime * orbitDirection * motionWeight;
        if (currentAngle >= 360f) currentAngle -= 360f;
        if (currentAngle < 0f) currentAngle += 360f;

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

        if (!isSlowingDown)
            enemy.transform.position = Vector3.Lerp(initialPosition, targetOrbitPos, motionWeight);
        else
            enemy.transform.position = Vector3.Lerp(slowdownStartPos, targetOrbitPos, motionWeight);

        Quaternion lookRot = Quaternion.LookRotation(targetPos - targetOrbitPos);
        float pitch = Mathf.Lerp(0f, Mathf.Lerp(-maxPitchAngle, maxPitchAngle, (yWave + downAmp) / (upAmp + downAmp)), motionWeight);
        float roll = Mathf.Cos(time * 2f) * maxRollAngle * motionWeight;
        Quaternion targetRot = Quaternion.Euler(pitch, lookRot.eulerAngles.y, roll);

        if (!isSlowingDown)
            enemy.transform.rotation = Quaternion.Slerp(initialRotation, targetRot, motionWeight);
        else
            enemy.transform.rotation = Quaternion.Slerp(slowdownStartRot, targetRot, motionWeight);
    }

    public override void FixedExecute(Enemy3 enemy) { }

    public override void Exit(Enemy3 enemy) { }

    private float GetInitialAngle(Enemy3 enemy)
    {
        Vector3 dir = (enemy.transform.position - enemy.Target.transform.position).normalized;
        return Mathf.Atan2(dir.z, dir.x) * Mathf.Rad2Deg;
    }
}



