using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E4DieState : State<Enemy4>
{
    private float _vibrateDuration;
    private float _fallDuration;
    private float _tiltMinAngle;
    private float _tiltMaxAngle;
    private float _sideMoveMin;
    private float _sideMoveMax;

    private enum Step { Vibrate, Fall, Done }
    private Step _step = Step.Vibrate;

    private float _timer = 0f;

    private Vector3 _startPosition;
    private Quaternion _startRotation;

    private float _fallStartHeight;
    private float _targetY = 0f;
    private Vector3 _fallEndPosition;

    private float _tiltAngle;
    private int _tiltDirection;

    private float _noiseSeedX;
    private float _noiseSeedZ;

    public E4DieState(float vibrateDuration, float fallDuration, float tiltMinAngle, float tiltMaxAngle, float sideMoveMin, float sideMoveMax)
    {
        _vibrateDuration = vibrateDuration;
        _fallDuration = fallDuration;
        _tiltMinAngle = tiltMinAngle;
        _tiltMaxAngle = tiltMaxAngle;
        _sideMoveMin = sideMoveMin;
        _sideMoveMax = sideMoveMax;
    }

    public override void Enter(Enemy4 enemy)
    {
        Debug.Log("E3DieState");

        enemy.NavMeshAgent.enabled = false;

        _startPosition = enemy.transform.position;
        _startRotation = enemy.transform.rotation;
        _fallStartHeight = _startPosition.y;

        _tiltDirection = Random.value < 0.5f ? -1 : 1;
        _tiltAngle = Random.Range(_tiltMinAngle, _tiltMaxAngle) * _tiltDirection;

        float sideMoveDistance = Random.Range(_sideMoveMin, _sideMoveMax);
        Vector3 sideDir = Vector3.Cross(Vector3.up, enemy.transform.forward).normalized * _tiltDirection;
        Vector3 sideOffset = sideDir * sideMoveDistance;

        _fallEndPosition = new Vector3(_startPosition.x + sideOffset.x, _targetY, _startPosition.z + sideOffset.z);

        _noiseSeedX = Random.Range(0f, 100f);
        _noiseSeedZ = Random.Range(0f, 100f);

        _timer = 0f;
        _step = Step.Vibrate;
    }

    public override void Execute(Enemy4 enemy)
    {
        _timer += Time.deltaTime;

        switch (_step)
        {
            case Step.Vibrate:
                HandleVibration(enemy);
                if (_timer >= _vibrateDuration)
                {
                    _step = Step.Fall;
                    _timer = 0f;
                }
                break;

            case Step.Fall:
                HandleFall(enemy);
                break;

            case Step.Done:
                enemy.ExplosionHandler.ExecuteExplosion();
                PlayerStatus.instance.damageController.CalculateGetDamage(40);
                enemy.gameObject.SetActive(false);
                break;
        }
    }

    private void HandleVibration(Enemy4 enemy)
    {
        Vector3 pos = _startPosition;

        float noiseX = (Mathf.PerlinNoise(_noiseSeedX, Time.time * 60f) - 0.5f) * 0.05f;
        float noiseZ = (Mathf.PerlinNoise(_noiseSeedZ, Time.time * 60f) - 0.5f) * 0.05f;

        pos.x += noiseX;
        pos.z += noiseZ;
        enemy.transform.position = pos;

        float roll = Mathf.Sin(Time.time * 50f) * 5f;
        float pitch = Mathf.Cos(Time.time * 50f) * 5f;
        enemy.transform.rotation = Quaternion.Euler(pitch, enemy.transform.rotation.eulerAngles.y, roll);
    }

    private void HandleFall(Enemy4 enemy)
    {
        float t = Mathf.Clamp01(_timer / _fallDuration);
        float easedT = t * t;

        Vector3 pos = Vector3.Lerp(_startPosition, _fallEndPosition, easedT);
        float y = Mathf.Lerp(_fallStartHeight, _targetY, easedT);
        pos.y = y;

        float pitch = Mathf.Cos(Time.time * 6f) * 7f * (1f - t);
        float roll = Mathf.Lerp(0f, _tiltAngle, easedT);

        enemy.transform.position = pos;
        enemy.transform.rotation = Quaternion.Euler(pitch, enemy.transform.rotation.eulerAngles.y, roll);

        if (t >= 1f)
        {
            _step = Step.Done;
        }
    }

    public override void FixedExecute(Enemy4 enemy) { }
    public override void Exit(Enemy4 enemy) { }
}
