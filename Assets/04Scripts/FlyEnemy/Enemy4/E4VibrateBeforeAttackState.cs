using UnityEngine;

public class E4VibrateBeforeAttackState : State<Enemy4>
{
    private enum Step { VibrateMove, Done }
    private Step _step = Step.VibrateMove;

    private float _duration;
    private float _maxPosAmplitude;
    private float _maxRotAmplitude;
    private float _maxSpeed;
    private float _accelerationPower;
    private float _targetY;

    private float _timer;
    private Vector3 _basePosition;
    private Quaternion _baseRotation;
    private Vector3 _moveDirection;
    private Vector3 _cumulativeMoveOffset;

    private Vector3 _targetPosition; // 🔸 상태 진입 시의 Target 위치 저장용

    public E4VibrateBeforeAttackState(
        float duration = 2f, float maxPosAmplitude = 0.03f,
        float maxRotAmplitude = 1.5f, float maxSpeed = 10f,
        float accelerationPower = 2.5f, float targetY = 0f)
    {
        _duration = duration;
        _maxPosAmplitude = maxPosAmplitude;
        _maxRotAmplitude = maxRotAmplitude;
        _maxSpeed = maxSpeed;
        _accelerationPower = accelerationPower;
        _targetY = targetY;
    }

    public override void Enter(Enemy4 enemy)
    {
        Debug.Log("Enter E4VibrateBeforeAttackState");

        enemy.SoundHandler.RunBGM();
        _step = Step.VibrateMove;
        _timer = 0f;
        _cumulativeMoveOffset = Vector3.zero;

        _basePosition = enemy.transform.position;
        _baseRotation = enemy.transform.rotation;
        _moveDirection = enemy.transform.forward.normalized;

        _targetPosition = enemy.Target.transform.position; 

        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;
        enemy.NavMeshAgent.isStopped = true;
    }

    public override void Execute(Enemy4 enemy)
    {
        switch (_step)
        {
            case Step.VibrateMove:
                HandleVibrateMove(enemy);
                break;
            case Step.Done:
                break;
        }
    }

    private void HandleVibrateMove(Enemy4 enemy)
    {
        _timer += Time.deltaTime;
        float t = Mathf.Clamp01(_timer / _duration);

        float speedFactor = Mathf.Lerp(3f, 20f, t);
        float posAmplitude = Mathf.Lerp(0f, _maxPosAmplitude, t);
        float rotAmplitude = Mathf.Lerp(0f, _maxRotAmplitude, t);

        Vector3 vibrateOffset = new Vector3(
            Mathf.Sin(Time.time * speedFactor * 1.3f),
            Mathf.Sin(Time.time * speedFactor * 1.7f),
            Mathf.Sin(Time.time * speedFactor * 2.1f)
        ) * posAmplitude;

        float pitchOffset = Mathf.Sin(Time.time * speedFactor * 1.5f) * rotAmplitude;
        float yawOffset = Mathf.Cos(Time.time * speedFactor * 2f) * rotAmplitude;
        Quaternion vibrateRotation = Quaternion.Euler(pitchOffset, yawOffset, 0f);

        enemy.transform.rotation = _baseRotation * vibrateRotation;

        float moveSpeed = Mathf.Pow(t, _accelerationPower) * _maxSpeed;
        _cumulativeMoveOffset += _moveDirection * moveSpeed * Time.deltaTime;

        Vector3 finalPos = _basePosition + _cumulativeMoveOffset + vibrateOffset;
        finalPos.y = Mathf.Lerp(_basePosition.y, _targetY+0.3f, t * t);
        enemy.transform.position = finalPos;

        float reachThreshold = 1.5f;
        if (Vector3.Distance(enemy.transform.position, _targetPosition) <= reachThreshold)
        {
            _step = Step.Done;

            Vector3 landPos = _targetPosition;
            landPos.y = _targetY;
            enemy.transform.position = landPos;
            enemy.transform.rotation = _baseRotation;

            enemy.NavMeshAgent.isStopped = true;
            enemy.ExplosionHandler.ExecuteExplosion();
            PlayerStatus.instance.damageController.CalculateGetDamage(40);
            enemy.gameObject.SetActive(false);
        }
    }

    public override void FixedExecute(Enemy4 enemy) { }

    public override void Exit(Enemy4 enemy) { }
}
