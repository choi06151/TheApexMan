using System.Collections;
using UnityEngine;

public class E3AttackState : State<Enemy3>
{
    private float _maxTime;
    private float _knockbackDistance;
    private float _knockbackDuration;
    private float _afterDelay;
    private float _wobbleAmplitude;
    private float _wobbleFrequency;
    private Vector3 _targetOffset;

    private enum Step { Wobble, Shoot, Knockback, Done }
    private Step _step = Step.Wobble;

    private float _curTime = 0f;

    private Vector3 _basePosition;
    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    public E3AttackState(float maxTime,float knockbackDistance,float knockbackDuration,float afterDelay,float wobbleAmplitude,float wobbleFrequency,Vector3 targetOffset)
    {
        _maxTime = maxTime;
        _knockbackDistance = knockbackDistance;
        _knockbackDuration = knockbackDuration;
        _afterDelay = afterDelay;
        _wobbleAmplitude = wobbleAmplitude;
        _wobbleFrequency = wobbleFrequency;
        _targetOffset = targetOffset;
    }

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("E3AttackState");

        _step = Step.Wobble;
        _curTime = 0f;
        enemy.NavMeshAgent.velocity = Vector3.zero;

        enemy.JudgeAttackHandler.SetIsAttacking();

        _basePosition = enemy.transform.position;

        Vector3 toTarget = enemy.Target.transform.position - enemy.transform.position;
        Quaternion lookRot = Quaternion.LookRotation(toTarget);
        Vector3 lookEuler = lookRot.eulerAngles;
        Vector3 curEuler = enemy.transform.localEulerAngles;
        enemy.transform.localEulerAngles = new Vector3(curEuler.x, lookEuler.y, curEuler.z);

        Vector3 from = enemy.transform.position;
        Vector3 to = enemy.Target.transform.position + _targetOffset;
        _midPoint = Vector3.Lerp(from, to, 0.5f);
        _direction = (to - from).normalized;
        _distance = Vector3.Distance(from, to);

        ParingMaker.instance.SpawnBulletParing(_maxTime, enemy.gameObject, _midPoint, _distance, _direction);
    }

    public override void Execute(Enemy3 enemy)
    {
        switch (_step)
        {
            case Step.Wobble:
                HandleWobble(enemy);
                break;
            case Step.Shoot:
                HandleShoot(enemy);
                break;
        }
    }

    private void HandleWobble(Enemy3 enemy)
    {
        float t = Time.time;
        Vector3 wobble = new Vector3(
            Mathf.Sin(t * _wobbleFrequency) * _wobbleAmplitude,
            Mathf.Sin(t * _wobbleFrequency * 1.3f) * _wobbleAmplitude,
            Mathf.Cos(t * _wobbleFrequency) * _wobbleAmplitude
        );

        enemy.transform.position = _basePosition + wobble;

        _curTime += Time.deltaTime;
        if (_curTime >= _maxTime)
        {
            _step = Step.Shoot;
        }
    }

    private void HandleShoot(Enemy3 enemy)
    {
        enemy.ShootHandler.SpawnBullet(0.1f, _midPoint, _distance, _direction);
        enemy.SoundHandler.PlayAttackSound();

        enemy.StartCoroutine(KnockbackThenDelay(enemy, -_direction, _knockbackDistance, _knockbackDuration, _afterDelay, () =>
        {
            _step = Step.Done;
            enemy.ChangeState(Enemy3State.AttackStance);
        }));

        _step = Step.Knockback;
    }

    private IEnumerator KnockbackThenDelay(Enemy3 enemy, Vector3 dir, float distance, float duration, float delay, System.Action onComplete)
    {
        Vector3 startPos = enemy.transform.position;
        Vector3 targetPos = startPos + dir.normalized * distance;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            enemy.transform.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        enemy.transform.position = targetPos;
        _basePosition = targetPos;

        yield return new WaitForSeconds(delay);
        onComplete?.Invoke();
    }

    public override void FixedExecute(Enemy3 enemy) { }
    public override void Exit(Enemy3 enemy) 
    {
        enemy.JudgeAttackHandler.ResetIsAttacking();
    }
}
