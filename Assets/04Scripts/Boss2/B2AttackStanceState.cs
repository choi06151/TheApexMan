using UnityEngine;
using UnityEngine.AI;

public class B2AttackStanceState : State<Boss2>
{
    private float _attackStanceSpeed = 3f;
    private float _attackDistance = 6f;
    private float _attackStanceToWalkDistance = 9f;

    private float _curTime;
    private float _pauseTime = 1.5f;
    private float _moveTime = 2f;

    private Vector3 _currentDestination;

    private enum InternalState { Moving, Paused }
    private InternalState _currentState;

    public B2AttackStanceState(float attackStanceSpeed, float attackDistance, float attackStanceToWalkDistance, float pauseTime, float moveTime)
    {
        _attackStanceSpeed = attackStanceSpeed;
        _attackDistance = attackDistance;
        _attackStanceToWalkDistance = attackStanceToWalkDistance;
        _pauseTime = pauseTime;
        _moveTime = moveTime;
    }

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("AttackStanceState");

        enemy.SoundHandler.MoveBGM();

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.ResetPath();
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;

        _curTime = 0f;
        _currentState = InternalState.Moving;

        SetNewDestination(enemy);
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.Target == null) return;

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss2State.Damaged);
            return;
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _attackDistance && enemy.AttackTimeHandler.CanAttack)
        {
            enemy.ChangeState(enemy.Boss2Phaze == Boss2Phaze.Phaze1 ? Boss2State.Phaze1Attack : Boss2State.Phaze2Attack);
            enemy.AttackTimeHandler.ResetAttackFlag();
            return;
        }

        if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Boss2State.Walk);
            return;
        }

        _curTime += Time.deltaTime;

        switch (_currentState)
        {
            case InternalState.Moving:
                HandleMovingState(enemy);
                break;
            case InternalState.Paused:
                HandlePausedState(enemy);
                break;
        }

        LookAtTarget(enemy);
    }

    private void HandleMovingState(Boss2 enemy)
    {
        if (_curTime >= _moveTime)
        {
            enemy.SoundHandler.StopBGM();
            _currentState = InternalState.Paused;
            _curTime = 0f;
            enemy.NavMeshAgent.ResetPath();
            return;
        }

        enemy.NavMeshAgent.SetDestination(_currentDestination);

        float distToDest = Vector3.Distance(enemy.transform.position, _currentDestination);
        if (distToDest < 0.5f)
        {
            SetNewDestination(enemy);
        }

        Vector3 toDest = (_currentDestination - enemy.transform.position).normalized;
        Vector3 toTarget = (enemy.Target.transform.position - enemy.transform.position).normalized;
        Vector3 targetRight = Vector3.Cross(Vector3.up, toTarget);
        float sideAmount = Mathf.Abs(Vector3.Dot(toDest, targetRight));
        float speedFactor = sideAmount > 0.8f ? 0.5f : 1f;

        enemy.NavMeshAgent.speed = Mathf.Lerp(enemy.NavMeshAgent.speed, _attackStanceSpeed * speedFactor, Time.deltaTime * 5f);
        enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude, 0.2f, Time.deltaTime);
    }

    private void HandlePausedState(Boss2 enemy)
    {
        if (_curTime >= _pauseTime)
        {
            enemy.SoundHandler.MoveBGM();
            _currentState = InternalState.Moving;
            _curTime = 0f;
            SetNewDestination(enemy);
            return;
        }

        enemy.Animator.SetFloat("moveSpeed", 0f, 0.2f, Time.deltaTime);
        enemy.NavMeshAgent.ResetPath();
    }

    private void SetNewDestination(Boss2 enemy)
    {
        const int maxAttempts = 10;
        Vector3 targetPos = enemy.Target.transform.position;
        Vector3 targetForward = enemy.Target.transform.forward;

        for (int i = 0; i < maxAttempts; i++)
        {
            // 기존 방식 유지
            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(_attackDistance - 0.5f, _attackStanceToWalkDistance);
            Vector3 candidate = targetPos + new Vector3(randomCircle.x, 0f, randomCircle.y);

            // 플레이어 기준 각도 제한 (정면 ±120도)
            Vector3 dirToCandidate = (candidate - targetPos).normalized;
            float angle = Vector3.Angle(targetForward, dirToCandidate);
            if (angle > 120f) continue;

            // ❗ NavMesh 유효성 검사 추가
            NavMeshPath path = new NavMeshPath();
            if (enemy.NavMeshAgent.CalculatePath(candidate, path) && path.status == NavMeshPathStatus.PathComplete)
            {
                _currentDestination = candidate;

                // 시각화 (선택된 경로)
                Debug.DrawLine(targetPos, candidate, Color.green, 2f);
                return;
            }
        }

        // fallback 목적지: 플레이어 앞쪽
        _currentDestination = targetPos + targetForward * (_attackDistance + 0.5f);
        Debug.DrawLine(targetPos, _currentDestination, Color.red, 2f);
    }

    private void LookAtTarget(Boss2 enemy)
    {
        Vector3 lookDir = (enemy.Target.transform.position - enemy.transform.position);
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(lookDir);
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRot, Time.deltaTime * 5f);
        }
    }

    public override void Exit(Boss2 enemy)
    {
        enemy.NavMeshAgent.isStopped = false;
    }

    public override void FixedExecute(Boss2 obj) { }
}

