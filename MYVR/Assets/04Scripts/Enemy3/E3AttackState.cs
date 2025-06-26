using UnityEngine;
using System.Collections;

public class E3AttackState : State<Enemy3>
{
    private float _curTime;
    private float _maxTime = 2f;

    private Vector3 _midPoint;
    private Vector3 _direction;
    private float _distance;

    private Vector3 basePosition;
    private float wobbleAmplitude = 0.03f;
    private float wobbleFrequency = 2f;

    private bool hasShot = false;

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("Enter AttackState");

        enemy.NavMeshAgent.velocity = Vector3.zero;

        _curTime = 0f;
        hasShot = false;
        basePosition = enemy.transform.position;

        // Y축만 즉시 타겟 방향으로 고정
        Vector3 toTarget = enemy.Target.transform.position - enemy.transform.position;
        Quaternion lookRot = Quaternion.LookRotation(toTarget);
        Vector3 lookEuler = lookRot.eulerAngles;

        Vector3 curEuler = enemy.transform.localEulerAngles;
        enemy.transform.localEulerAngles = new Vector3(curEuler.x, lookEuler.y, curEuler.z);

        // 공격 계산
        Vector3 from = enemy.transform.position;
        Vector3 to = enemy.Target.transform.position;
        to.y -= 0.1f;

        _midPoint = Vector3.Lerp(from, to, 0.5f);
        _direction = (to - from).normalized;
        _distance = Vector3.Distance(from, to);

        ParingMaker.instance.SpawnBulletParing(1f, enemy.gameObject, _midPoint, _distance, _direction);
    }

    public override void Execute(Enemy3 enemy)
    {
        // 흔들림 효과 유지
        float t = Time.time;
        Vector3 wobble = new Vector3(
            Mathf.Sin(t * wobbleFrequency) * wobbleAmplitude,
            Mathf.Sin(t * wobbleFrequency * 1.3f) * wobbleAmplitude,
            Mathf.Cos(t * wobbleFrequency) * wobbleAmplitude
        );
        enemy.transform.position = basePosition + wobble;

        // 공격 타이밍
        _curTime += Time.deltaTime;
        if (_curTime > _maxTime && !hasShot)
        {
            hasShot = true;
            enemy.ShootHandler.SpawnBullet(1f, _midPoint, _distance, _direction);

            enemy.StartCoroutine(KnockbackThenDelay(enemy, -_direction, 0.2f, 0.1f, 1f, () =>
            {
                enemy.ChangeState(Enemy3State.AttackStance);
            }));

            _curTime = -999; // 중복 방지
        }
    }

    public override void FixedExecute(Enemy3 enemy) { }

    public override void Exit(Enemy3 enemy) { }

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
        basePosition = targetPos;

        yield return new WaitForSeconds(delay);
        onComplete?.Invoke();
    }
}
