using System.Collections;
using UnityEngine;

public class E4VibrateBeforeAttackState : State<Enemy4>
{
    private float duration = 2f;
    private float timer = 0f;

    private Vector3 basePosition;
    private Quaternion baseRotation;

    private float maxPosAmplitude = 0.03f;
    private float maxRotAmplitude = 1.5f;

    private float maxSpeed = 10f;
    private float accelerationPower = 2.5f;

    private Vector3 moveDirection;
    private Vector3 cumulativeMoveOffset;

    public override void Enter(Enemy4 enemy)
    {
        Debug.Log("E4VibrateBeforeAttackState");

        timer = 0f;
        cumulativeMoveOffset = Vector3.zero;

        basePosition = enemy.transform.position;
        baseRotation = enemy.transform.rotation;

        moveDirection = enemy.transform.forward.normalized;

        enemy.NavMeshAgent.enabled = false;
    }

    public override void Execute(Enemy4 enemy)
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / duration);

        float speedFactor = Mathf.Lerp(3f, 20f, t);
        float posAmplitude = Mathf.Lerp(0f, maxPosAmplitude, t);
        float rotAmplitude = Mathf.Lerp(0f, maxRotAmplitude, t);

        Vector3 vibrateOffset = new Vector3(
            Mathf.Sin(Time.time * speedFactor * 1.3f),
            Mathf.Sin(Time.time * speedFactor * 1.7f),
            Mathf.Sin(Time.time * speedFactor * 2.1f)
        ) * posAmplitude;

        float pitchOffset = Mathf.Sin(Time.time * speedFactor * 1.5f) * rotAmplitude;
        float yawOffset = Mathf.Cos(Time.time * speedFactor * 2f) * rotAmplitude;
        Quaternion vibrateRotation = Quaternion.Euler(pitchOffset, yawOffset, 0f);

        float moveSpeed = Mathf.Pow(t, accelerationPower) * maxSpeed;
        cumulativeMoveOffset += moveDirection * moveSpeed * Time.deltaTime;

        enemy.transform.position = basePosition + cumulativeMoveOffset + vibrateOffset;
        enemy.transform.rotation = baseRotation * vibrateRotation;
    }

    public override void FixedExecute(Enemy4 enemy) { }

    public override void Exit(Enemy4 enemy)
    {
        enemy.transform.position = basePosition + cumulativeMoveOffset;
        enemy.transform.rotation = baseRotation;
    }
}


