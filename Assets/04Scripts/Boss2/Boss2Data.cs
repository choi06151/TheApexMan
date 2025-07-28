using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "B2Data", menuName = "EnemyData/Boss2")]
public class Boss2Data : ScriptableObject
{
    [Header("AttackTimeHandlerData")]
    [SerializeField] private float _minAttackCoolTime = 5f;                   //최소 공격 대기시간
    [SerializeField] private float _maxAttackCoolTime = 10f;                   //최대 공격 대기시간

    [Header("AvoidHandlerData")]
    [SerializeField] private int _maxDamagedAvoidCount = 6;             //최대 피격 수(무적판정되기 위한)
    [SerializeField] private int _minDamagedAvoidCount = 2;             //최소 피격 수(무적판정되기 위한)

    [Header("ManageData")]
    [SerializeField] private float _maxHealth = 999999f;                //최대체력
    [SerializeField] private float _moveToAttackStanceDistance = 7f;    //Walk->AttackStance 전환되는 거리
    [SerializeField] private float _attackStanceToWalkDistance = 9f;    //AttackStance->Walk 전환되는 거리
    [SerializeField] private float _attackDistance = 3f;                //AttackStance->Attack 전환되는 거리 (공격 사거리)
    [SerializeField] private float _walkSpeed = 3f;                     //Walk 이동속도
    [SerializeField] private float _attackStanceSpeed = 3f;             //AttackStance 이동속도

    [Header("WalkStateData")]
    [SerializeField]private float _minCircleDistance = 4f;
    [SerializeField]private float _maxCircleDistance = 7f;
    [SerializeField]private float _changeTime = 3f;

    [Header("AttackStanceStateData")]
    [SerializeField] private float _pauseTime = 1.5f;                   //AttackStance상태에서 정지상태 지속시간
    [SerializeField] private float _moveTime = 2f;                      //AttackStance상태에서 이동상태 지속시간

    [Header("PhazeChangeStateData")]
    [SerializeField] private float _changeDelay = 3f;                   //PhazeChange->AttackStance상태 전환 대기시간

    [Header("Phaze1AttackStateData")]
    [SerializeField] private float _phaze1AttackParringExistTime = 1.0f;            //Attack전환 후 패링 지속시간
    [SerializeField] private float _phaze1AttackRot = 15f;                                   //직선베기 패링 각도
    [SerializeField] private Vector3 _phaze1AttackAddPos = new Vector3(0f, -0.7f, 0f);    //직선베기 위치 추가조정
    [SerializeField]private float _moveFrontTime = 0.5f;
    [SerializeField]private float _moveBackTime = 0.5f;
    [SerializeField]private float _waitAttackTime = 2f;
    [SerializeField]private float _waitAfterAttackTime = 1f;
    [SerializeField]private float _waitAfterAttackRotateSpeed = 5f;
    [SerializeField]private float _minBackMoveAngle = -30f;
    [SerializeField]private float _maxBackMoveAngle = 30f;
    [SerializeField]private float _frontMoveDistance = 2.5f;
    [SerializeField] private float _backMoveDistance = 5f;

    [Header("Phaze2AttackStateData")]
    [SerializeField] private float _phaze2AttackParringExistTime = 1.0f;            //Attack전환 후 패링 지속시간
    //[SerializeField] private float _phaze2AttackRot = -49f;                                  //사선베기 패링 각도
    [SerializeField] private Vector3 _phaze2AttackAddPos = new Vector3(0f, -0.7f, 0f);       //사선베기 위치 추가조정
    [SerializeField]private float _rotateSpeed = 5f;
    [SerializeField]private int _attackRepeatCount = 3;
    [SerializeField]private float _waitBeforeTeleport = 0.7f;
    [SerializeField] private float _waitAfterTeleport = 1.45f;

    [Header("StunStateData")]
    [SerializeField] private float _stunTime = 1f;                      //스턴 지속 시간
    [SerializeField] private float _stunDistance = 1f; //스턴 당할 시 설정할 플레이어 앞 거리

    public float MinAttackCoolTime => _minAttackCoolTime;
    public float MaxAttackCoolTime => _maxAttackCoolTime;
    public int MaxDamagedAvoidCount => _maxDamagedAvoidCount;
    public int MinDamagedAvoidCount => _minDamagedAvoidCount;
    public float MaxHealth => _maxHealth;
    public float MoveToAttackStanceDistance => _moveToAttackStanceDistance;
    public float AttackStanceToWalkDistance => _attackStanceToWalkDistance;
    public float AttackDistance => _attackDistance;
    public float WalkSpeed => _walkSpeed;
    public float AttackStanceSpeed => _attackStanceSpeed;

    public float MinCircleDistance => _minCircleDistance;
    public float MaxCircleDistance => _maxCircleDistance;
    public float ChangeTime => _changeTime;

    public float PauseTime => _pauseTime; 
    public float MoveTime => _moveTime;   
    public float ChangeDelay => _changeDelay; 

    public float Phaze1AttackParringExistTime => _phaze1AttackParringExistTime;
    public float Phaze1AttackRot => _phaze1AttackRot;
    public Vector3 Phaze1AttackAddPos => _phaze1AttackAddPos;
    public float MoveFrontTime => _moveFrontTime;
    public float MoveBackTime => _moveBackTime;
    public float WaitAttackTime => _waitAttackTime;
    public float WaitAfterAttackTime => _waitAfterAttackTime;
    public float WaitAfterAttackRotateSpeed => _waitAfterAttackRotateSpeed;
    public float MinBackMoveAngle => _minBackMoveAngle;
    public float MaxBackMoveAngle => _maxBackMoveAngle;
    public float FrontMoveDistance => _frontMoveDistance;
    public float BackMoveDistance => _backMoveDistance;

    //public float Phaze2AttackRot => _phaze2AttackRot;
    public Vector3 Phaze2AttackAddPos => _phaze2AttackAddPos;
    public float Phaze2AttackParringExistTime => _phaze2AttackParringExistTime;
    public float RotateSpeed => _rotateSpeed;
    public int AttackRepeatCount => _attackRepeatCount;
    public float WaitBeforeTeleport => _waitBeforeTeleport;
    public float WaitAfterTeleport => _waitAfterTeleport;


    public float StunTime => _stunTime;
    public float StunDistance => _stunDistance;
    
}
