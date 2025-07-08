using UnityEngine;

public class B2Phaze1AttackState : State<Boss2>
{
    private float _parringExistTime = 1f;
    private float _attackRot;
    private Vector3 _attackAddPos;

    private enum PhaseStep { MoveFront, Wait1_4Sec, MoveBack, Wait1Sec, Done }
    private PhaseStep _step;
    private float _elapsed;
    private Vector3 _startPos;
    private Vector3 _endPos;
    private Quaternion _startRot;
    private Quaternion _endRot;

    public override void Enter(Boss2 enemy)
    {
        Debug.Log("B2Phaze1AttackState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.speed = 0;
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        dir.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(dir);

        enemy.Animator.SetTrigger("doPhaze1Attack");

        // 초기 상태
        _step = PhaseStep.MoveFront;
        _elapsed = 0f;

        SetupFrontMove(enemy);
    }

    public override void Execute(Boss2 enemy)
    {
        if (enemy.Target == null) return;

        if (enemy.StunHandler.IsStunned)
        {
            enemy.ChangeState(Boss2State.Stuned);
            return;
        }

        _elapsed += Time.deltaTime;

        switch (_step)
        {
            case PhaseStep.MoveFront:
                float t1 = Mathf.Clamp01(_elapsed / 0.5f);
                enemy.transform.position = Vector3.Lerp(_startPos, _endPos, t1);
                enemy.transform.rotation = Quaternion.Slerp(_startRot, _endRot, t1);

                if (t1 >= 1f)
                {
                    _step = PhaseStep.Wait1_4Sec;
                    _elapsed = 0f;
                    _attackAddPos = new Vector3(0, -0.7f, 0);
                    ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attackRot, _attackAddPos);
                }
                break;

            case PhaseStep.Wait1_4Sec:
                if (_elapsed >= 2f)
                {
                    SetupBackMove(enemy);
                    _step = PhaseStep.MoveBack;
                    _elapsed = 0f;
                }
                break;

            case PhaseStep.MoveBack:
                float t2 = Mathf.Clamp01(_elapsed / 0.5f);
                enemy.transform.position = Vector3.Lerp(_startPos, _endPos, t2);
                enemy.transform.rotation = Quaternion.Slerp(_startRot, _endRot, t2);

                if (t2 >= 1f)
                {
                    _step = PhaseStep.Wait1Sec;
                    _elapsed = 0f;
                }
                break;

            case PhaseStep.Wait1Sec:
                {
                    // 점진적으로 플레이어 방향을 바라보게 회전
                    Vector3 toPlayer = enemy.Target.transform.position - enemy.transform.position;
                    toPlayer.y = 0f;
                    if (toPlayer.sqrMagnitude > 0.01f)  // 너무 가까울 땐 회전 안 함
                    {
                        Quaternion lookRot = Quaternion.LookRotation(toPlayer.normalized);
                        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRot, Time.deltaTime * 5f);
                    }

                    if (_elapsed >= 1f)
                    {
                        enemy.ChangeState(Boss2State.AttackStance);
                        _step = PhaseStep.Done;
                    }
                }
                break;

        }
    }

    private void SetupFrontMove(Boss2 enemy)
    {
        Vector3 dir = (enemy.transform.position - enemy.Target.transform.position).normalized;
        dir.y = 0f;

        _startPos = enemy.transform.position;
        _endPos = enemy.Target.transform.position + dir * 2.5f;
        _endPos.y = _startPos.y;

        _startRot = enemy.transform.rotation;
        _endRot = Quaternion.LookRotation(-dir);
    }

    private void SetupBackMove(Boss2 enemy)
    {
        Vector3 baseDir = (enemy.transform.position - enemy.Target.transform.position).normalized;
        baseDir.y = 0f;

        float randAngle = Random.Range(-30f, 30f);
        Quaternion rot = Quaternion.AngleAxis(randAngle, Vector3.up);
        Vector3 moveDir = rot * baseDir;

        _startPos = enemy.transform.position;
        _endPos = _startPos + moveDir * 5f;
        _endPos.y = _startPos.y;

        _startRot = enemy.transform.rotation;
        _endRot = Quaternion.LookRotation(-moveDir);
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy)
    {
        _step = PhaseStep.Done;
        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
