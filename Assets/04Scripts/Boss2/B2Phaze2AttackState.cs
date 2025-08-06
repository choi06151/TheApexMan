using UnityEngine;

public class B2Phaze2AttackState : State<Boss2>
{
    private float _parringExistTime = 1f;
    private float _attackRot;
    private Vector3 _attackAddPos = new Vector3(0,-1f,0);
    private float _rotateSpeed = 5f;
    private int _attackRepeatCount = 3;
    private float _waitBeforeTeleport = 0.7f;
    private float _waitAfterTeleport = 1.45f;
    private float _stunDistance = 1f;

    private int _currentAttack = 0;
    private float _curTime = 0f;

    private enum AttackPhase
    {
        PlayAnimation,
        WaitBeforeTeleport,
        TeleportAndParing,
        WaitAfterTeleport
    }
    private AttackPhase _phase = AttackPhase.PlayAnimation;

    private bool _isInitialized = false;

    public B2Phaze2AttackState(float parringExistTime,Vector3 attackAddPos,float rotateSpeed,int attackRepeatCount,float waitBeforeTeleport,float waitAfterTeleport, float stunDistance)
    {
        _parringExistTime = parringExistTime;
        _attackAddPos = attackAddPos;
        _rotateSpeed = rotateSpeed;
        _attackRepeatCount = attackRepeatCount;
        _waitBeforeTeleport = waitBeforeTeleport;
        _waitAfterTeleport = waitAfterTeleport;
        _stunDistance = stunDistance;
    }


    public override void Enter(Boss2 enemy)
    {
        Debug.Log("B2Phaze2AttackState Enter");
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

        _currentAttack = 0;
        _curTime = 0f;
        _phase = AttackPhase.PlayAnimation;
        _isInitialized = true;
    }

    public override void Execute(Boss2 enemy)
    {
        if (!_isInitialized || enemy == null || enemy.Target == null) return;

        if (enemy.StunHandler.IsStunned)
        {
            MoveInFrontOfPlayer(enemy, _stunDistance);
            enemy.ChangeState(Boss2State.Stuned);
            return;
        }

        _curTime += Time.deltaTime;

        switch (_phase)
        {
            case AttackPhase.PlayAnimation:
                if (_currentAttack >= _attackRepeatCount)
                {
                    enemy.ChangeState(Boss2State.AttackStance);
                    return;
                }

                _attackRot = Random.Range(-90, 90);
                enemy.Animator.SetTrigger("doPhaze2Attack");
                enemy.SoundHandler.Phaze2AttackSound();
                ParingMaker.instance.SpawnSwordParing(_parringExistTime, enemy.gameObject, _attackRot, _attackAddPos);
                enemy.WeaponParticleHandler.ResumeParticle();
                _currentAttack++;
                _curTime = 0f;
                _phase = AttackPhase.WaitBeforeTeleport;
                break;

            case AttackPhase.WaitBeforeTeleport:
                if (_curTime >= _waitBeforeTeleport)
                {
                    _curTime = 0f;
                    _phase = AttackPhase.TeleportAndParing;
                }
                break;

            case AttackPhase.TeleportAndParing:
                PerformTeleport(enemy);
                _curTime = 0f;
                _phase = AttackPhase.WaitAfterTeleport;
                enemy.WeaponParticleHandler.PauseParticle();
                break;

            case AttackPhase.WaitAfterTeleport:
                RotateSmoothlyToPlayer(enemy);

                if (_curTime >= _waitAfterTeleport)
                {
                    _curTime = 0f;
                    _phase = AttackPhase.PlayAnimation;
                }
                break;
        }
    }

    private void PerformTeleport(Boss2 enemy)
    {
        Vector3 toTarget = enemy.Target.transform.position - enemy.transform.position;
        toTarget.y = 0f;

        if (toTarget != Vector3.zero)
        {
            Vector3 direction = toTarget.normalized;
            enemy.transform.rotation = Quaternion.LookRotation(direction);

            Vector3 targetPosition = enemy.Target.transform.position + direction * 5f;
            targetPosition.y = enemy.transform.position.y;

            enemy.transform.position = targetPosition;
        }
    }

    private void RotateSmoothlyToPlayer(Boss2 enemy)
    {
        Vector3 toTarget = enemy.Target.transform.position - enemy.transform.position;
        toTarget.y = 0f;

        if (toTarget != Vector3.zero)
        {
            Quaternion targetRot = Quaternion.LookRotation(toTarget);
            enemy.transform.rotation = Quaternion.Slerp(enemy.transform.rotation, targetRot, Time.deltaTime * _rotateSpeed);
        }
    }

    private void MoveInFrontOfPlayer(Boss2 enemy, float distance)
    {
        if (enemy.Target == null) return;

        Vector3 forward = enemy.Target.transform.forward;
        Vector3 targetPosition = enemy.Target.transform.position + forward.normalized * distance;
        targetPosition.y = enemy.transform.position.y;

        enemy.transform.position = targetPosition;
    }


    public override void FixedExecute(Boss2 enemy) { }

    public override void Exit(Boss2 enemy)
    {
        _isInitialized = false;

        enemy.JudgeAttackHandler.ResetIsAttacking();
        enemy.WeaponParticleHandler.PauseParticle();

        if (enemy.AvoidHandler.IsAvoid)
        {
            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
        }
    }
}
