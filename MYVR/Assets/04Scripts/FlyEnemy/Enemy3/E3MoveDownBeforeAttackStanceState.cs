using UnityEngine;

public class E3MoveDownBeforeAttackStanceState : State<Enemy3>
{
    private float _moveDuration;
    private float _moveHeight;
    private float _rotateSpeed;

    private enum Step { RotateXZ, MoveDown, Done }
    private Step _step = Step.RotateXZ;

    private float _curTime;
    private Vector3 _startPos;
    private Vector3 _targetPos;
    private Quaternion _targetRot;

    public E3MoveDownBeforeAttackStanceState(float moveDuration = 1f, float moveHeight = 2f, float rotateSpeed = 5f)
    {
        _moveDuration = moveDuration;
        _moveHeight = moveHeight;
        _rotateSpeed = rotateSpeed;
    }

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("Enter E3MoveDownBeforeAttackStanceState");

        enemy.NavMeshAgent.enabled = false;

        _curTime = 0f;
        _startPos = enemy.transform.position;
        _targetPos = _startPos - new Vector3(0f, _moveHeight, 0f);

        if (enemy.Target != null)
        {
            Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
            _targetRot = Quaternion.LookRotation(dir);
        }
        else
        {
            _targetRot = enemy.transform.rotation;
        }

        _step = Step.RotateXZ;
    }

    public override void Execute(Enemy3 enemy)
    {
        switch (_step)
        {
            case Step.RotateXZ:
                HandleRotateXZ(enemy);
                break;
            case Step.MoveDown:
                HandleMoveDown(enemy);
                break;
        }
    }

    public override void FixedExecute(Enemy3 enemy) { }

    public override void Exit(Enemy3 enemy)
    {
        enemy.NavMeshAgent.enabled = true;
    }

    private void HandleRotateXZ(Enemy3 enemy)
    {
        float targetY = _targetRot.eulerAngles.y;

        Quaternion current = enemy.transform.rotation;
        float newY = Mathf.LerpAngle(current.eulerAngles.y, targetY, Time.deltaTime * _rotateSpeed);

        enemy.transform.rotation = Quaternion.Euler(0f, newY, 0f);

        float angleDiff = Mathf.Abs(Mathf.DeltaAngle(newY, targetY));
        if (angleDiff < 1f)
        {
            _curTime = 0f;
            _step = Step.MoveDown;
        }
    }


    private void HandleMoveDown(Enemy3 enemy)
    {
        _curTime += Time.deltaTime;
        float t = Mathf.Clamp01(_curTime / _moveDuration);
        float newY = Mathf.Lerp(_startPos.y, _targetPos.y, t);
        enemy.transform.position = new Vector3(_startPos.x, newY, _startPos.z);

        // 매 프레임 회전 유지
        if (enemy.Target != null)
        {
            Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
            float yAngle = Quaternion.LookRotation(dir).eulerAngles.y;
            enemy.transform.localRotation = Quaternion.Euler(0f, yAngle, 0f);
        }

        if (t >= 1f)
        {
            _step = Step.Done;
            enemy.ChangeState(Enemy3State.AttackStance);
        }
    }
}


