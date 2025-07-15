using System.Collections;
using UnityEngine;

public class E3FlyState : State<Enemy3>
{
    // 설정 값
    private float _moveToAttackStanceDistance;
    private float _customFlyingY;
    private float _zigzagAmplitude;
    private float _zigzagFrequency;
    private float _maxRollAngle;
    private float _pitchAngle;
    private float _preTurnDelay;
    private float _slowSpeed;
    private float _normalSpeed;
    private float _damping;

    // 내부 상태
    private float _curZAngle = 0f;
    private float _curXAngle = 0f;
    private float _yAngle = 0f;

    private enum Step { Flying, Slowing, Done }
    private Step _step = Step.Flying;

    private Vector3 _dir;
    private Vector3 _right;
    private Vector3 _offset;

    public E3FlyState(
        float moveToAttackStanceDistance,
        float customFlyingY = 5f,
        float zigzagAmplitude = 3.0f,
        float zigzagFrequency = 2.0f,
        float maxRollAngle = 20f,
        float pitchAngle = 30f,
        float preTurnDelay = 0.1f,
        float slowSpeed = 0.1f,
        float normalSpeed = 5f,
        float damping = 2.5f
    )
    {
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
        _customFlyingY = customFlyingY;
        _zigzagAmplitude = zigzagAmplitude;
        _zigzagFrequency = zigzagFrequency;
        _maxRollAngle = maxRollAngle;
        _pitchAngle = pitchAngle;
        _preTurnDelay = preTurnDelay;
        _slowSpeed = slowSpeed;
        _normalSpeed = normalSpeed;
        _damping = damping;
    }

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("Enter E3FlyState");

        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _normalSpeed;

        _curZAngle = 0f;
        _curXAngle = _pitchAngle;
        _step = Step.Flying;
    }

    public override void Execute(Enemy3 enemy)
    {
        if (enemy.Target == null) return;

        UpdateDirection(enemy);
        UpdateZigzagOffset();

        switch (_step)
        {
            case Step.Flying:
                HandleFlying(enemy);
                break;

            case Step.Slowing:
                HandleSlowing(enemy);
                break;

            case Step.Done:
                return;
        }

        ApplyTransform(enemy);
        UpdateSpeed(enemy);
        TryStateTransition(enemy);
    }

    public override void FixedExecute(Enemy3 enemy) { }
    public override void Exit(Enemy3 enemy) { }

    private void UpdateDirection(Enemy3 enemy)
    {
        _dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        _right = Vector3.Cross(Vector3.up, _dir).normalized;

        if (_dir != Vector3.zero)
            _yAngle = Quaternion.LookRotation(_dir).eulerAngles.y;
    }

    private void UpdateZigzagOffset()
    {
        float time = Time.time;
        float wave = Mathf.Sin(time * _zigzagFrequency);
        _offset = _right * wave * _zigzagAmplitude;
    }

    private void HandleFlying(Enemy3 enemy)
    {
        _curXAngle = _pitchAngle;

        float futureWave = Mathf.Sin((Time.time + _preTurnDelay) * _zigzagFrequency);
        float targetRoll = Mathf.Sign(futureWave) * _maxRollAngle;

        _curZAngle = Mathf.LerpAngle(_curZAngle, targetRoll, Time.deltaTime * 5f);

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);
        if (distance <= _moveToAttackStanceDistance)
        {
            _step = Step.Slowing;
        }
    }

    private void HandleSlowing(Enemy3 enemy)
    {
        _curXAngle *= Mathf.Exp(-Time.deltaTime * _damping);
        _curZAngle *= Mathf.Exp(-Time.deltaTime * _damping);

        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.isStopped = true;
    }

    private void ApplyTransform(Enemy3 enemy)
    {
        Vector3 nextPos = enemy.NavMeshAgent.nextPosition;
        nextPos.y = _customFlyingY;
        enemy.transform.position = nextPos + _offset;

        Vector3 euler = new Vector3(_curXAngle, _yAngle, _curZAngle);
        enemy.transform.localEulerAngles = euler;
    }

    private void UpdateSpeed(Enemy3 enemy)
    {
        float targetSpeed = (_step == Step.Slowing) ? _slowSpeed : _normalSpeed;
        enemy.NavMeshAgent.speed = Mathf.MoveTowards(enemy.NavMeshAgent.speed, targetSpeed, Time.deltaTime * 5f);
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }

    private void TryStateTransition(Enemy3 enemy)
    {
        if (_step == Step.Slowing &&
            Mathf.Abs(_curXAngle) < 1f &&
            Mathf.Abs(_curZAngle) < 1f)
        {
            _step = Step.Done;
            enemy.ChangeState(Enemy3State.MoveDownBeforeAttackStance);
        }
    }
}
