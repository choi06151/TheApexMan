using UnityEngine;

public class B2Phaze1AttackState : State<Boss2>
{
    private float _parringExistTime = 1f;
    private float _attackRot;
    private Vector3 _attackAddPos;
    private float _moveFrontTime = 0.5f;
    private float _moveBackTime = 0.5f;
    private float _waitAttackTime = 2f;
    private float _waitAfterAttackTime = 1f;
    private float _waitAfterAttackRotateSpeed = 5f;
    private float _minBackMoveAngle = -30f;
    private float _maxBackMoveAngle = 30f;
    private float _frontMoveDistance = 2.5f;
    private float _backMoveDistance = 5f;

    private enum PhaseStep { MoveFront, WaitAttack, MoveBack, WaitAfterAttack, Done }
    private PhaseStep _step;
    private float _curTime;
    private Vector3 _startPos;
    private Vector3 _endPos;
    private Quaternion _startRot;
    private Quaternion _endRot;

    public B2Phaze1AttackState(float parringExistTime,float attackRot,Vector3 attackAddPos,float moveFrontTime,float moveBackTime,float waitAttackTime,
        float waitAfterAttackTime,float waitAfterAttackRotateSpeed,float minBackMoveAngle,float maxBackMoveAngle,float frontMoveDistance,float backMoveDistance)
    {
        _parringExistTime = parringExistTime;
        _attackRot = attackRot;
        _attackAddPos = attackAddPos;
        _moveFrontTime = moveFrontTime;
        _moveBackTime = moveBackTime;
        _waitAttackTime = waitAttackTime;
        _waitAfterAttackTime = waitAfterAttackTime;
        _waitAfterAttackRotateSpeed = waitAfterAttackRotateSpeed;
        _minBackMoveAngle = minBackMoveAngle;
        _maxBackMoveAngle = maxBackMoveAngle;
        _frontMoveDistance = frontMoveDistance;
        _backMoveDistance = backMoveDistance;
    }


    public override void Enter(Boss2 enemy)
    {
        Debug.Log("B2Phaze1AttackState");
        enemy.SoundHandler.StopBGM();

        enemy.NavMeshAgent.isStopped = true;
        enemy.NavMeshAgent.ResetPath();
        enemy.NavMeshAgent.velocity = Vector3.zero;
        enemy.NavMeshAgent.updatePosition = true;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.speed = 0;
        enemy.Animator.SetFloat("moveSpeed", 0f);
        enemy.AvoidHandler.SetIsAvoidTrue();
        enemy.StunHandler.StopStun();

        enemy.JudgeAttackHandler.SetIsAttacking();
        enemy.WeaponParticleHandler.ResumeParticle();

        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        dir.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(dir);

        enemy.Animator.SetTrigger("doPhaze1Attack");

        _step = PhaseStep.MoveFront;
        _curTime = 0f;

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

        _curTime += Time.deltaTime;

        switch (_step)
        {
            case PhaseStep.MoveFront:
                float t1 = Mathf.Clamp01(_curTime / _moveFrontTime);
                enemy.transform.position = Vector3.Lerp(_startPos, _endPos, t1);
                enemy.transform.rotation = Quaternion.Slerp(_startRot, _endRot, t1);

                if (t1 >= 1f)
                {
                    _step = PhaseStep.WaitAttack;
                    _curTime = 0f;
                    enemy.SoundHandler.Phaze1AttackSound();
                    ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attackRot, _attackAddPos);
                }
                break;

            case PhaseStep.WaitAttack:
                if (_curTime >= _waitAttackTime)
                {
                    SetupBackMove(enemy);
                    _step = PhaseStep.MoveBack;
                    _curTime = 0f;
                }
                break;

            case PhaseStep.MoveBack:
                float t2 = Mathf.Clamp01(_curTime / _moveBackTime);
                enemy.transform.position = Vector3.Lerp(_startPos, _endPos, t2);
                enemy.transform.rotation = Quaternion.Slerp(_startRot, _endRot, t2);

                if (t2 >= 1f)
                {        
                    enemy.JudgeAttackHandler.ResetIsAttacking();
                    enemy.WeaponParticleHandler.PauseParticle();
                    _step = PhaseStep.WaitAfterAttack;
                    _curTime = 0f;
                }
                break;

            case PhaseStep.WaitAfterAttack:
                {
                    Vector3 toPlayer = enemy.Target.transform.position - enemy.transform.position;
                    toPlayer.y = 0f;
                    if (toPlayer.sqrMagnitude > 0.01f) 
                    {
                        Quaternion lookRot = Quaternion.LookRotation(toPlayer.normalized);
                        enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, lookRot, Time.deltaTime * _waitAfterAttackRotateSpeed);
                    }

                    if (_curTime >= _waitAfterAttackTime)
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
        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position);
        dir.y = 0f;
        dir.Normalize();

        _startPos = enemy.transform.position;

        _endPos = enemy.Target.transform.position - dir * _frontMoveDistance;
        _endPos.y = _startPos.y;

        Vector3 moveDir = _endPos - _startPos;
        moveDir.y = 0f;
        _startRot = enemy.transform.rotation;
        _endRot = Quaternion.LookRotation(moveDir);
    }



    private void SetupBackMove(Boss2 enemy)
    {
        Vector3 baseDir = (enemy.transform.position - enemy.Target.transform.position).normalized;
        baseDir.y = 0f;

        float randAngle = Random.Range(_minBackMoveAngle, _maxBackMoveAngle);
        Quaternion rot = Quaternion.AngleAxis(randAngle, Vector3.up);
        Vector3 moveDir = rot * baseDir;

        _startPos = enemy.transform.position;
        _endPos = _startPos + moveDir * _backMoveDistance;
        _endPos.y = _startPos.y;

        _startRot = enemy.transform.rotation;
        _endRot = Quaternion.LookRotation(-moveDir);
    }

    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy)
    {
        _step = PhaseStep.Done;
        enemy.WeaponParticleHandler.PauseParticle();

        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
