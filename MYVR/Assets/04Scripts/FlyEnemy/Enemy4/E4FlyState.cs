using UnityEngine;

public class E4FlyState : State<Enemy4>
{
    private float _flyingHeight;
    private float _normalSpeed;
    private float _slowSpeed;
    private float _pitchLerpDuration;
    private float _moveToAttackStanceDistance;

    private enum Step { Fly, SlowApproach, Done }
    private Step _step = Step.Fly;

    private float _currentPitchAngle = 30f;
    private float _startPitchAngle;
    private float _targetLookPitchAngle;

    private float _pitchLerpTimer = 0f;
    private float _yAngle = 0f;

    public E4FlyState(float flyingHeight = 3f,float normalSpeed = 2f,float slowSpeed = 0.1f,float pitchLerpDuration = 1f,float moveToAttackStanceDistance = 6f)
    {
        _flyingHeight = flyingHeight;
        _normalSpeed = normalSpeed;
        _slowSpeed = slowSpeed;
        _pitchLerpDuration = pitchLerpDuration;
        _moveToAttackStanceDistance = moveToAttackStanceDistance;
    }

    public override void Enter(Enemy4 enemy)
    {
        Debug.Log("Enter E4FlyState");

        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.speed = _normalSpeed;

        _step = Step.Fly;
        _currentPitchAngle = 30f;
    }

    public override void Execute(Enemy4 enemy)
    {
        if (enemy.Target == null) return;

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        if (dir != Vector3.zero)
        {
            _yAngle = Quaternion.LookRotation(dir).eulerAngles.y;
        }

        ApplyTransform(enemy);

        switch (_step)
        {
            case Step.Fly:
                HandleFly(enemy);
                break;
            case Step.SlowApproach:
                HandleSlowApproach(enemy);
                break;
            case Step.Done:
                break;
        }
    }

    public override void FixedExecute(Enemy4 enemy) { }

    public override void Exit(Enemy4 enemy) { }

    private void HandleFly(Enemy4 enemy)
    {
        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);
        if (distance <= _moveToAttackStanceDistance)
        {
            _step = Step.SlowApproach;
            _startPitchAngle = _currentPitchAngle;

            Vector3 toTarget = (enemy.Target.transform.position - enemy.transform.position).normalized;
            Quaternion lookRot = Quaternion.LookRotation(toTarget);
            _targetLookPitchAngle = lookRot.eulerAngles.x;

            _pitchLerpTimer = 0f;
        }

        enemy.NavMeshAgent.speed = Mathf.MoveTowards(enemy.NavMeshAgent.speed, _normalSpeed, Time.deltaTime * 5f);
    }

    private void HandleSlowApproach(Enemy4 enemy)
    {
        _pitchLerpTimer += Time.deltaTime;
        float t = Mathf.Clamp01(_pitchLerpTimer / _pitchLerpDuration);
        _currentPitchAngle = Mathf.LerpAngle(_startPitchAngle, _targetLookPitchAngle, t);

        enemy.NavMeshAgent.speed = Mathf.MoveTowards(enemy.NavMeshAgent.speed, _slowSpeed, Time.deltaTime * 5f);

        if (_pitchLerpTimer >= _pitchLerpDuration)
        {
            _step = Step.Done;
            enemy.ChangeState(Enemy4State.VibrateBeforeAttack);
            return;
        }
    }

    private void ApplyTransform(Enemy4 enemy)
    {
        Vector3 nextPos = enemy.NavMeshAgent.nextPosition;
        nextPos.y = _flyingHeight;
        enemy.transform.position = nextPos;

        enemy.transform.localEulerAngles = new Vector3(_currentPitchAngle, _yAngle, 0f);
        enemy.NavMeshAgent.SetDestination(enemy.Target.transform.position);
    }
}

