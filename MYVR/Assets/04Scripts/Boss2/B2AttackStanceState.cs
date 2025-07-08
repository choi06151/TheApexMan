using UnityEngine;

public class B2AttackStanceState : State<Boss2>
{
    private float _attackStanceSpeed = 3f;
    private float _attackDistance = 6f;
    private float _attackStanceToWalkDistance = 9f;

    private float _stateTimer;
    private float _nextStateChangeTime;
    private bool _isPaused;

    private Vector3 _currentDestination;

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("AttackStanceState");

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = true;
        enemy.NavMeshAgent.speed = _attackStanceSpeed;

        _isPaused = false;
        _stateTimer = 0f;
        _nextStateChangeTime = Random.Range(1.5f, 3f);

        SetNewDestination(enemy);
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.Target == null) return;

        if (enemy.DamageHandler.IsDamaged)
        {
            enemy.ChangeState(Boss2State.Damaged);
        }

        float distance = Vector3.Distance(enemy.transform.position, enemy.Target.transform.position);

        if (distance <= _attackDistance)
        {
            if (enemy.AttackTimeHandler.CanAttack)
            {
                if(enemy.Boss2Phaze == Boss2Phaze.Phaze1)
                    enemy.ChangeState(Boss2State.Phaze1Attack);
                else if (enemy.Boss2Phaze == Boss2Phaze.Phaze2)
                    enemy.ChangeState(Boss2State.Phaze2Attack);
                enemy.AttackTimeHandler.ResetAttackFlag();
            }
        }
        else if (distance >= _attackStanceToWalkDistance)
        {
            enemy.ChangeState(Boss2State.Walk);
            return;
        }

        _stateTimer += Time.deltaTime;

        // 상태 전환 타이머
        if (_stateTimer >= _nextStateChangeTime)
        {
            _isPaused = !_isPaused;
            _stateTimer = 0f;
            _nextStateChangeTime = Random.Range(1.5f, 3f);

            if (!_isPaused)
            {
                SetNewDestination(enemy);
            }
            else
            {
                enemy.NavMeshAgent.ResetPath();
            }
        }

        if (_isPaused)
        {
            enemy.Animator.SetFloat("moveSpeed", 0f);
        }
        else
        {
            // 목적지 설정
            enemy.NavMeshAgent.SetDestination(_currentDestination);
            // 목적지 거의 도달했으면 새 목적지 설정
            float distToDest = Vector3.Distance(enemy.transform.position, _currentDestination);
            if (distToDest < 0.5f)
            {
                SetNewDestination(enemy);
            }

            // ✅ 좌우 이동 판별을 위한 벡터 계산
            Vector3 toDestination = (_currentDestination - enemy.transform.position).normalized;
            Vector3 toTarget = (enemy.Target.transform.position - enemy.transform.position).normalized;
            Vector3 targetRight = Vector3.Cross(Vector3.up, toTarget); // 타겟 기준 오른쪽

            // ✅ 내적 값이 클수록 좌우 방향
            float sideAmount = Mathf.Abs(Vector3.Dot(toDestination, targetRight));

            // ✅ 좌우 이동이면 속도 줄이기
            if (sideAmount > 0.8f)
                enemy.NavMeshAgent.speed = _attackStanceSpeed * 0.5f; // 좌우 이동 시 절반 속도
            else
                enemy.NavMeshAgent.speed = _attackStanceSpeed;

            enemy.Animator.SetFloat("moveSpeed", enemy.NavMeshAgent.velocity.magnitude);
        }

        // 항상 플레이어를 바라보게
        Vector3 lookDir = (enemy.Target.transform.position - enemy.transform.position);
        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, Quaternion.LookRotation(lookDir), Time.deltaTime * 5f);
    }

    private void SetNewDestination(Boss2 enemy)
    {
        const int maxAttempts = 20;

        Vector3 targetPos = enemy.Target.transform.position;
        Vector3 targetForward = enemy.Target.transform.forward;

        for (int i = 0; i < maxAttempts; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(6f, 9f);
            Vector3 candidate = targetPos + new Vector3(randomCircle.x, 0, randomCircle.y);

            Vector3 dirToCandidate = (candidate - targetPos).normalized;
            float angle = Vector3.Angle(targetForward, dirToCandidate);

            // ⛔️ 플레이어 뒤쪽(±60도) 제외: 허용 각도는 -60° ~ +120°
            if (angle > 120f) continue;

            float distance = Vector3.Distance(candidate, targetPos);
            if (distance >= 6f && distance <= 9f)
            {
                _currentDestination = candidate;
                return;
            }
        }

        // 실패 시 현재 위치 유지
        _currentDestination = enemy.transform.position;
    }


    public override void Exit(Boss2 enemy)
    {
        enemy.NavMeshAgent.isStopped = false;
    }

    public override void FixedExecute(Boss2 obj) { }
}
