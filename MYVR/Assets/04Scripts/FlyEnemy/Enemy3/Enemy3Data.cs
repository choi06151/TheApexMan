using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "E3Data", menuName = "EnemyData/Enemy3")]
public class Enemy3Data : ScriptableObject
{
    [Header("ExplosionHandler")]
    [SerializeField] private GameObject _explosionPrefab;

    [Header("ManageData")]
    [SerializeField] private float _maxHealth = 999999f;                //최대체력
    [SerializeField] private float _moveToAttackStanceDistance = 4f;    //Walk->AttackStance 전환되는 거리

    [Header("FlyStateData")]
    [SerializeField] private float _customFlyingY = 5f;             //비행 중 유지할 고정 고도 (Y축)
    [SerializeField] private float _zigzagAmplitude = 3f;           //좌우 지그재그 이동의 폭
    [SerializeField] private float _zigzagFrequency = 2f;           //지그재그의 진동 주기(속도)
    [SerializeField] private float _maxRollAngle = 20f;             //흔들릴 때 최대 롤(좌우 기울기)
    [SerializeField] private float _pitchAngle = 30f;               //정면을 향해 고정된 기울기 (Pitch)
    [SerializeField] private float _preTurnDelay = 0.1f;            //미래 파형을 미리 예측하기 위한 시간 오프셋
    [SerializeField] private float _slowSpeed = 0.1f;               //감속 시 목표 속도
    [SerializeField] private float _normalSpeed = 5f;               //기본 비행 속도
    [SerializeField] private float _damping = 2.5f;                 //감속 시 Pitch, Roll 각도를 지수적으로 줄이는 계수

    [Header("AttackStanceData")]
    [SerializeField] private float _orbitSpeed = 50f;               //적이 플레이어를 중심으로 회전(공전)하는 속도 (도/초 단위)
    [SerializeField] private float _orbitHeightAmplitude = 0.5f;    //상하 흔들림의 진폭 (y축 진동의 크기)
    [SerializeField] private float _orbitHeightFrequency = 2f;      //상하 흔들림의 주파수 (1초당 진동 횟수)
    [SerializeField] private float _orbitMaxRollAngle = 25f;        //회전 중 몸을 좌우로 기울이는 최대 각도 (Z축 Roll)
    [SerializeField] private float _orbitMaxPitchAngle = 15f;       //상하 위치에 따라 몸을 앞뒤로 기울이는 최대 각도 (X축 Pitch)
    [SerializeField] private float _orbitEnterLerpTime = 1f;        //궤도 진입 시 보간 시간 (회전 시작 가속 구간)
    [SerializeField] private float _orbitExitLerpTime = 1f;         //궤도 종료 시 보간 시간 (회전 감속 구간)
    [SerializeField] private float _orbitSlowdownDuration = 1.5f;   //하나의 궤도를 돈 후 다음 궤도로 넘어가기 전 감속(슬로우) 시간
    [SerializeField] private int _orbitRepeatCountMin = 2;          //최소 궤도 반복 횟수
    [SerializeField] private int _orbitRepeatCountMax = 5;          //최대 궤도 반복 횟수
    [SerializeField] private float _orbitDurationMin = 2.5f;        //하나의 궤도를 도는 데 걸리는 최소 시간
    [SerializeField] private float _orbitDurationMax = 4.5f;        //하나의 궤도를 도는 데 걸리는 최대 시간
    [SerializeField] private float _orbitRadiusMin = 8f;            //궤도의 최소 반지름
    [SerializeField] private float _orbitRadiusMax = 12f;           //궤도의 최대 반지름

    [Header("MoveDownBeforeAttackStanceData")]
    [SerializeField] private float _moveDownDuration = 1f;          //적이 천천히 내려오는 데 걸리는 총 시간 (초)
    [SerializeField] private float _moveDownHeight = 2f;            //적이 내려올 높이(Y축 거리)
    [SerializeField] private float _rotateToTargetSpeed = 5f;       //플레이어 방향으로 회전하는 속도 (보간 속도)

    [Header("DieStateData")]
    [SerializeField] private float _dieVibrateDuration = 0.5f;
    [SerializeField] private float _dieFallDuration = 2f;
    [SerializeField] private float _dieTiltMinAngle = 15f;
    [SerializeField] private float _dieTiltMaxAngle = 45f;
    [SerializeField] private float _dieSideMoveMin = 3f;
    [SerializeField] private float _dieSideMoveMax = 5f;

    [Header("AttackStateData")]
    [SerializeField] private float _attackMaxTime = 1.5f;
    [SerializeField] private float _attackWobbleAmplitude = 0.03f;
    [SerializeField] private float _attackWobbleFrequency = 2f;
    [SerializeField] private float _attackKnockbackDistance = 0.2f;
    [SerializeField] private float _attackKnockbackDuration = 0.1f;
    [SerializeField] private float _attackAfterDelay = 1f;
    [SerializeField] private Vector3 _attackTargetOffset = new Vector3(0f, -0.1f, 0f);

    public GameObject ExplosionPrefab => _explosionPrefab;
    public float MaxHealth => _maxHealth;
    public float MoveToAttackStanceDistance => _moveToAttackStanceDistance;

    public float CustomFlyingY => _customFlyingY;
    public float ZigzagAmplitude => _zigzagAmplitude;
    public float ZigzagFrequency => _zigzagFrequency;
    public float MaxRollAngle => _maxRollAngle;
    public float PitchAngle => _pitchAngle;
    public float PreTurnDelay => _preTurnDelay;
    public float SlowSpeed => _slowSpeed;
    public float NormalSpeed => _normalSpeed;
    public float Damping => _damping;

    public float OrbitSpeed => _orbitSpeed;
    public float OrbitHeightAmplitude => _orbitHeightAmplitude;
    public float OrbitHeightFrequency => _orbitHeightFrequency;
    public float OrbitMaxRollAngle => _orbitMaxRollAngle;
    public float OrbitMaxPitchAngle => _orbitMaxPitchAngle;
    public float OrbitEnterLerpTime => _orbitEnterLerpTime;
    public float OrbitExitLerpTime => _orbitExitLerpTime;
    public float OrbitSlowdownDuration => _orbitSlowdownDuration;
    public int OrbitRepeatCountMin => _orbitRepeatCountMin;
    public int OrbitRepeatCountMax => _orbitRepeatCountMax;
    public float OrbitDurationMin => _orbitDurationMin;
    public float OrbitDurationMax => _orbitDurationMax;
    public float OrbitRadiusMin => _orbitRadiusMin;
    public float OrbitRadiusMax => _orbitRadiusMax;

    public float MoveDownDuration => _moveDownDuration;
    public float MoveDownHeight => _moveDownHeight;
    public float RotateToTargetSpeed => _rotateToTargetSpeed;

    public float DieVibrateDuration => _dieVibrateDuration;
    public float DieFallDuration => _dieFallDuration;
    public float DieTiltMinAngle => _dieTiltMinAngle;
    public float DieTiltMaxAngle => _dieTiltMaxAngle;
    public float DieSideMoveMin => _dieSideMoveMin;
    public float DieSideMoveMax => _dieSideMoveMax;

    public float AttackMaxTime => _attackMaxTime;
    public float AttackWobbleAmplitude => _attackWobbleAmplitude;
    public float AttackWobbleFrequency => _attackWobbleFrequency;
    public float AttackKnockbackDistance => _attackKnockbackDistance;
    public float AttackKnockbackDuration => _attackKnockbackDuration;
    public float AttackAfterDelay => _attackAfterDelay;
    public Vector3 AttackTargetOffset => _attackTargetOffset;
}
