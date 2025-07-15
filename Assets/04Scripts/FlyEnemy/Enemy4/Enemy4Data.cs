using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "EnemyData/Enemy4", fileName = "E4Data")]
public class Enemy4Data : ScriptableObject
{
    [Header("ExplosionHandler")]
    [SerializeField] private GameObject _explosionPrefab;

    [Header("ManageData")]
    [SerializeField] private float _maxHealth = 999999f;
    [SerializeField] private float _moveToAttackStanceDistance = 4f;

    [Header("FlyStateData")]
    [SerializeField] private float _flyHeight = 3f;
    [SerializeField] private float _flyNormalSpeed = 2f;
    [SerializeField] private float _flySlowSpeed = 0.1f;
    [SerializeField] private float _flyPitchLerpDuration = 1f;

    [Header("DieStateData")]
    [SerializeField] private float _dieVibrateDuration = 0.5f;
    [SerializeField] private float _dieFallDuration = 2f;
    [SerializeField] private float _dieTiltMinAngle = 15f;
    [SerializeField] private float _dieTiltMaxAngle = 45f;
    [SerializeField] private float _dieSideMoveMin = 3f;
    [SerializeField] private float _dieSideMoveMax = 5f;

    [Header("VibrateBeforeAttackState Data")]
    [SerializeField] private float _vibrateDuration = 2f;           // 진동 지속 시간
    [SerializeField] private float _vibrateMaxPosAmplitude = 0.03f; // 위치 진폭
    [SerializeField] private float _vibrateMaxRotAmplitude = 1.5f;  // 회전 진폭
    [SerializeField] private float _vibrateMaxSpeed = 10f;          // 최대 이동 속도
    [SerializeField] private float _vibrateAccelerationPower = 2.5f;// 가속 파워
    [SerializeField] private float _vibrateTargetY = 0f;            // 바닥 높이 기준

    public GameObject ExplosionPrefab => _explosionPrefab;

    public float MaxHealth => _maxHealth;
    public float MoveToAttackStanceDistance => _moveToAttackStanceDistance;

    public float FlyHeight => _flyHeight;
    public float FlyNormalSpeed => _flyNormalSpeed;
    public float FlySlowSpeed => _flySlowSpeed;
    public float FlyPitchLerpDuration => _flyPitchLerpDuration;

    public float DieVibrateDuration => _dieVibrateDuration;
    public float DieFallDuration => _dieFallDuration;
    public float DieTiltMinAngle => _dieTiltMinAngle;
    public float DieTiltMaxAngle => _dieTiltMaxAngle;
    public float DieSideMoveMin => _dieSideMoveMin;
    public float DieSideMoveMax => _dieSideMoveMax;

    public float VibrateDuration => _vibrateDuration;
    public float VibrateMaxPosAmplitude => _vibrateMaxPosAmplitude;
    public float VibrateMaxRotAmplitude => _vibrateMaxRotAmplitude;
    public float VibrateMaxSpeed => _vibrateMaxSpeed;
    public float VibrateAccelerationPower => _vibrateAccelerationPower;
    public float VibrateTargetY => _vibrateTargetY;
}
