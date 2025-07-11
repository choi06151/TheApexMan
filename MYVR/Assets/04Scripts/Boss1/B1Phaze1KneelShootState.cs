using UnityEngine;

public class B1Phaze1KneelShootState : State<Boss1>
{
    private float _parringExistTime = 1f;
    private float _waitBeforeShoot = 0.5f;
    private float _shootDelay;
    private float _aimStart = 0.1f;
    private float _aimEnd = 0.433f;

    private int _shootCount=3;
    private int _curShootCount;
    private float _curTime;

    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    private float _afterShootWaitTime;
    private float _curAfterShootWaitTime;

    private enum PhaseStep
    {
        WaitBeforeShoot,
        Aim,
        Shoot,
        WaitAfterShoot,
        Done
    }

    private PhaseStep _step;

    public B1Phaze1KneelShootState(float parringExistTime, float standShootWaitTime, float kneelShootWaitTime, int minRepeatCount, int maxRepeatCount, float shootDelay)
    {
        _parringExistTime = parringExistTime;
        _waitBeforeShoot = kneelShootWaitTime;
        //_shootCount = Random.Range(minRepeatCount, maxRepeatCount + 1);
        _shootDelay = shootDelay;
    }

    public override void Enter(Boss1 enemy)
    {
        Debug.Log("B1Phaze1KneelShootState");

        enemy.NavMeshAgent.isStopped = true;
        enemy.Animator.SetFloat("moveSpeed", 0f);

        _curShootCount = 0;
        _curTime = 0f;
        _step = PhaseStep.WaitBeforeShoot;

        enemy.Animator.SetTrigger("doKneelShoot");
    }

    public override void Execute(Boss1 enemy)
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            enemy.ChangeState(Boss1State.Phaze1Roll);
            return;
        }

        _curTime += Time.deltaTime;

        switch (_step)
        {
            case PhaseStep.WaitBeforeShoot:
                HandleWaitBeforeShoot();
                break;
            case PhaseStep.Aim:
                HandleAim(enemy);
                break;
            case PhaseStep.Shoot:
                HandleShoot(enemy);
                break;
            case PhaseStep.WaitAfterShoot:
                HandleWaitAfterShoot(enemy);
                break;
        }
    }

    public override void FixedExecute(Boss1 enemy) { }

    public override void Exit(Boss1 enemy)
    {
        _step = PhaseStep.Done;
    }

    private void HandleWaitBeforeShoot()
    {
        if (_curTime >= _waitBeforeShoot)
        {
            _curTime = 0f;
            _step = PhaseStep.Aim;
        }
    }

    private void HandleAim(Boss1 enemy)
    {
        if (_curShootCount >= _shootCount)
        {
            _step = PhaseStep.WaitAfterShoot;
            _afterShootWaitTime = Random.Range(2f, 4f);
            _curAfterShootWaitTime = 0f;

            enemy.AvoidHandler.ResetIsAvoid();
            enemy.DamageHandler.ResetIsDamaged();
            return;
        }

        if (_curTime >= _aimStart && _curTime < _aimEnd)
        {
            LookAtTarget(enemy);
        }

        if (_curTime >= _aimEnd)
        {
            LookAtTarget(enemy);

            Vector3 from = enemy.RifleShootPos.position;
            Vector3 to = enemy.Target.transform.position;
            to.y -= 0.1f;

            _midPoint = Vector3.Lerp(from, to, 0.5f);
            _direction = (to - from).normalized;
            _distance = Vector3.Distance(from, to);

            enemy.Animator.Play("KneelShoot", 0, 0f);
            ParingMaker.instance.SpawnBulletParing(_parringExistTime, enemy.gameObject, _midPoint, _distance, _direction);

            _curTime = 0f;
            _step = PhaseStep.Shoot;
        }
    }

    private void HandleShoot(Boss1 enemy)
    {
        if (_curTime >= _shootDelay)
        {
            enemy.ShootHandler.SpawnBullet(0.1f, _midPoint, _distance, _direction);
            _curShootCount++;

            _curTime = 0f;
            _step = PhaseStep.Aim;
        }
    }

    private void HandleWaitAfterShoot(Boss1 enemy)
    {
        _curAfterShootWaitTime += Time.deltaTime;
        if (_curAfterShootWaitTime >= _afterShootWaitTime)
        {
            enemy.ChangeState(Boss1State.Phaze1AttackStance);
            _step = PhaseStep.Done;
        }
    }

    private void LookAtTarget(Boss1 enemy)
    {
        Vector3 dir = (enemy.Target.transform.position - enemy.transform.position).normalized;
        dir.y = 0f;
        enemy.transform.rotation = Quaternion.LookRotation(dir);
    }
}
