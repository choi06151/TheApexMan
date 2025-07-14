using System.Collections;
using UnityEngine;

public class E3AttackStanceState : State<Enemy3>
{
    private  float _orbitSpeed;
    private  float _heightAmplitude;
    private  float _heightFrequency;
    private  float _maxRollAngle;
    private  float _maxPitchAngle;
    private  float _enterLerpTime;
    private  float _exitLerpTime;
    private  float _slowdownDuration;
    private  int _minOrbitRepeat;
    private  int _maxOrbitRepeat;
    private  float _minOrbitDuration;
    private  float _maxOrbitDuration;
    private  float _minOrbitRadius;
    private  float _maxOrbitRadius;

    private enum Step { Orbiting, Slowing, Done }
    private Step _step = Step.Orbiting;

    private float _motionWeight;
    private float _orbitTimer;
    private float _orbitDuration;
    private float _currentAngle;
    private int _orbitDirection;

    private float _slowdownTimer;
    private int _orbitRepeatCount;
    private int _currentOrbitIndex;

    private float _baseHeight;
    private float _orbitRadius;

    private Vector3 _initialPos;
    private Quaternion _initialRot;
    private Vector3 _slowdownStartPos;
    private Quaternion _slowdownStartRot;

    public E3AttackStanceState(float orbitSpeed,float heightAmplitude,float heightFrequency,float maxRollAngle,float maxPitchAngle,
        float enterLerpTime,float exitLerpTime,float slowdownDuration,int orbitRepeatCountMin,int orbitRepeatCountMax,float orbitDurationMin,
            float orbitDurationMax,float orbitRadiusMin,float orbitRadiusMax)
    {
        _orbitSpeed = orbitSpeed;
        _heightAmplitude = heightAmplitude;
        _heightFrequency = heightFrequency;
        _maxRollAngle = maxRollAngle;
        _maxPitchAngle = maxPitchAngle;
        _enterLerpTime = enterLerpTime;
        _exitLerpTime = exitLerpTime;
        _slowdownDuration = slowdownDuration;
        _minOrbitRepeat = orbitRepeatCountMin;
        _maxOrbitRepeat = orbitRepeatCountMax;
        _minOrbitDuration = orbitDurationMin;
        _maxOrbitDuration = orbitDurationMax;
        _minOrbitRadius = orbitRadiusMin;
        _maxOrbitRadius = orbitRadiusMax;
    }

    public override void Enter(Enemy3 enemy)
    {
        Debug.Log("Enter E3AttackStanceState");

        enemy.NavMeshAgent.isStopped = false;
        enemy.NavMeshAgent.updatePosition = false;
        enemy.NavMeshAgent.updateRotation = false;

        _orbitRadius = Random.Range(_minOrbitRadius, _maxOrbitRadius);
        _orbitRepeatCount = Random.Range(_minOrbitRepeat, _maxOrbitRepeat + 1);
        _currentOrbitIndex = 0;

        _baseHeight = enemy.transform.position.y;
        _currentAngle = GetInitialAngle(enemy);

        StartNewOrbit(enemy);
    }

    public override void Execute(Enemy3 enemy)
    {
        switch (_step)
        {
            case Step.Orbiting:
                HandleOrbiting(enemy);
                break;

            case Step.Slowing:
                HandleSlowing(enemy);
                break;

            case Step.Done:
                break;
        }

        UpdateTransform(enemy);
        TryTransition(enemy);
    }

    public override void FixedExecute(Enemy3 enemy) { }

    public override void Exit(Enemy3 enemy) { }

    private void StartNewOrbit(Enemy3 enemy)
    {
        _orbitDuration = Random.Range(_minOrbitDuration, _maxOrbitDuration);
        _orbitDirection = Random.value < 0.5f ? 1 : -1;

        _motionWeight = 0f;
        _orbitTimer = 0f;

        _initialPos = enemy.transform.position;
        _initialRot = enemy.transform.rotation;
        _slowdownTimer = 0f;

        _step = Step.Orbiting;
    }

    private void HandleOrbiting(Enemy3 enemy)
    {
        _orbitTimer += Time.deltaTime;

        if (_orbitTimer >= _orbitDuration)
        {
            _step = Step.Slowing;
            _slowdownTimer = 0f;
            _slowdownStartPos = enemy.transform.position;
            _slowdownStartRot = enemy.transform.rotation;
            return;
        }

        float t = _orbitTimer / _orbitDuration;

        if (t < _enterLerpTime)
            _motionWeight = Mathf.SmoothStep(0f, 1f, t / _enterLerpTime);
        else if (t > _orbitDuration - _exitLerpTime)
            _motionWeight = Mathf.SmoothStep(1f, 0f, (t - (_orbitDuration - _exitLerpTime)) / _exitLerpTime);
        else
            _motionWeight = 1f;
    }

    private void HandleSlowing(Enemy3 enemy)
    {
        _slowdownTimer += Time.deltaTime;
        float t = Mathf.Clamp01(_slowdownTimer / _slowdownDuration);
        _motionWeight = Mathf.SmoothStep(1f, 0f, t);

        if (t >= 1f)
        {
            _currentOrbitIndex++;

            if (_currentOrbitIndex >= _orbitRepeatCount)
            {
                _step = Step.Done;
                enemy.ChangeState(Enemy3State.Attack);
            }
            else
            {
                StartNewOrbit(enemy);
            }
        }
    }

    private void UpdateTransform(Enemy3 enemy)
    {
        float deltaTime = Time.deltaTime;
        float time = Time.time;

        _currentAngle += _orbitSpeed * deltaTime * _orbitDirection * _motionWeight;
        _currentAngle %= 360f;

        Vector3 target = enemy.Target.transform.position;
        float rad = _currentAngle * Mathf.Deg2Rad;
        Vector3 offset = new Vector3(Mathf.Cos(rad), 0, Mathf.Sin(rad)) * _orbitRadius;

        float wave = Mathf.Sin(time * _heightFrequency);
        float yAmp = wave >= 0 ? _heightAmplitude * 0.7f : _heightAmplitude * 0.3f;
        float height = _baseHeight + wave * yAmp;

        Vector3 targetOrbitPos = target + offset;
        targetOrbitPos.y = height;

        enemy.transform.position = (_step == Step.Orbiting)
            ? Vector3.Lerp(_initialPos, targetOrbitPos, _motionWeight)
            : Vector3.Lerp(_slowdownStartPos, targetOrbitPos, _motionWeight);

        Quaternion lookRot = Quaternion.LookRotation(target - targetOrbitPos);
        float pitch = Mathf.Lerp(0f, Mathf.Lerp(-_maxPitchAngle, _maxPitchAngle, (wave + 1f) / 2f), _motionWeight);
        float roll = Mathf.Cos(time * 2f) * _maxRollAngle * _motionWeight;
        Quaternion targetRot = Quaternion.Euler(pitch, lookRot.eulerAngles.y, roll);

        enemy.transform.rotation = (_step == Step.Orbiting)
            ? Quaternion.Slerp(_initialRot, targetRot, _motionWeight)
            : Quaternion.Slerp(_slowdownStartRot, targetRot, _motionWeight);
    }

    private void TryTransition(Enemy3 enemy)
    {
    }

    private float GetInitialAngle(Enemy3 enemy)
    {
        Vector3 dir = (enemy.transform.position - enemy.Target.transform.position).normalized;
        return Mathf.Atan2(dir.z, dir.x) * Mathf.Rad2Deg;
    }
}
