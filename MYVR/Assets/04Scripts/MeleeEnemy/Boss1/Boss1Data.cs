using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "B1Data", menuName = "EnemyData/Boss1")]
public class Boss1Data : ScriptableObject
{
    [Header("AttackTimeHandlerData")]
    [SerializeField] private float _minWaitTime = 2f;                   //최소 공격 대기시간
    [SerializeField] private float _maxWaitTime = 5f;                   //최대 공격 대기시간

    [Header("AvoidHandlerData")]
    [SerializeField] private int _maxDamagedAvoidCount = 6;             //최대 피격 수(무적판정되기 위한)
    [SerializeField] private int _minDamagedAvoidCount = 2;             //최소 피격 수(무적판정되기 위한)
    [SerializeField] private int _maxAttackAvoidCount = 4;              //최대 공격 캔슬 수(무적판정되기 위한)
    [SerializeField] private int _minAttackAvoidCount = 2;              //최소 공격 캔슬 수(무적판정되기 위한)

    [Header("DamageHandlerData")]
    [SerializeField] private float _maxHealth = 999999f;                //최대체력

    [Header("ShootHandlerData")]
    [SerializeField] private GameObject _bulletPrefab;

    [Header("ManageData")]
    [SerializeField] private float _moveToAttackStanceDistance = 4f;    //Walk->AttackStance 전환되는 거리
    [SerializeField] private float _attackStanceToWalkDistance = 6f;    //AttackStance->Walk 전환되는 거리
    [SerializeField] private float _attackDistance = 3f;                //AttackStance->Attack 전환되는 거리 (공격 사거리)

    [Header("WalkStateData")]
    [SerializeField] private float _walkSpeed = 3f;                     //Walk 이동속도

    [Header("AttackStanceStateData")]
    [SerializeField] private float _attackStanceSpeed = 1f;             //AttackStance 이동속도

    [Header("JumpAttackStateData")]
    [SerializeField] private float _jumpAttackFirstRot = -49f;                                   //이중베기 패링 각도
    [SerializeField] private Vector3 _jumpAttackFirstAddPos = new Vector3(-0.1f, -0.7f, 0f);     //이중베기 위치 추가조정
    [SerializeField] private float _jumpAttackSecondRot = -49f;                                  //이중베기 패링 각도
    [SerializeField] private Vector3 _jumpAttackSecondAddPos = new Vector3(0f, -0.7f, 0f);       //이중베기 위치 추가조정
    [SerializeField] private float _jumpAttackThirdRots;                                  //이중베기 패링 각도
    [SerializeField] private Vector3 _jumpAttackThirdAddPos;
    [SerializeField] private float _jumpAttackFourthRots;                                  //이중베기 패링 각도
    [SerializeField] private Vector3 _jumpAttackFourthAddPos;
    [SerializeField] private float _jumpAttackParringExistTime;

    [Header("AlbowAttackStateData")]
    [SerializeField] private float[] _albowAttackRots;                                  //이중베기 패링 각도
    [SerializeField] private Vector3[] _albowAttackAddPos;                         //이중베기 위치 추가조정
    [SerializeField] private float[] _albowAttackParringTimes;
    [SerializeField] private float _albowAttackParringExistTime;

    [Header("AttackStateData")]
    [SerializeField] private float[] _comboAttackRots;                                  //이중베기 패링 각도
    [SerializeField] private Vector3[] _comboAttackAddPos;                         //이중베기 위치 추가조정
    [SerializeField] private float[] _comboAttackParringTimes;
    [SerializeField] private float _comboAttackParringExistTime = 1.0f;                       //Attack전환 후 패링 지속시간

    [Header("ShootStateData")]                            
    [SerializeField] private float _shootParringExistTime = 1.0f;                       //Attack전환 후 패링 지속시간
    [SerializeField] private float _standShootDelay = 0.433f;
    [SerializeField] private float _kneelShootDelay = 0.866f;
    [SerializeField] private int _minRepeatCount = 2;
    [SerializeField] private int _maxRepeatCount = 6;
    [SerializeField] private float _bulletParringExistTime = 1f;
    [SerializeField] private float _shootDelay = 0.633f;

    [Header("StunStateData")]
    [SerializeField] private float _stunTime = 2f;                      //스턴 지속 시간

    public float MinWaitTime => _minWaitTime;
    public float MaxWaitTime => _maxWaitTime;
    public int MaxDamagedAvoidCount => _maxDamagedAvoidCount;
    public int MinDamagedAvoidCount => _minDamagedAvoidCount;
    public int MaxAttackAvoidCount => _maxAttackAvoidCount;
    public int MinAttackAvoidCount => _minAttackAvoidCount;
    public float MaxHealth => _maxHealth;
    public GameObject BulletPrefab => _bulletPrefab;
    public float MoveToAttackStanceDistance => _moveToAttackStanceDistance;
    public float AttackStanceToWalkDistance => _attackStanceToWalkDistance;
    public float AttackDistance => _attackDistance;
    public float WalkSpeed => _walkSpeed;
    public float AttackStanceSpeed => _attackStanceSpeed;
    public float ShootParringExistTime => _shootParringExistTime;
    public float StandShootDelay => _standShootDelay;
    public float KneelShootDelay => _kneelShootDelay;
    public int MinRepeatCount => _minRepeatCount;
    public int MaxRepeatCount => _maxRepeatCount;
    public float BulletParringExistTime => _bulletParringExistTime;
    public float ShootDelay => _shootDelay;
    public float JumpAttackFirstRot => _jumpAttackFirstRot;
    public Vector3 JumpAttackFirstAddPos => _jumpAttackFirstAddPos;
    public float JumpAttackSecondRot => _jumpAttackSecondRot;
    public Vector3 JumpAttackSecondAddPos => _jumpAttackSecondAddPos;
    public float JumpAttackThirdRots => _jumpAttackThirdRots;
    public Vector3 JumpAttackThirdAddPos=> _jumpAttackThirdAddPos;
    public float JumpAttackFourthRots => _jumpAttackFourthRots;
    public Vector3 JumpAttackFourthAddPos => _jumpAttackFourthAddPos;
    public float JumpAttackParringExistTime => _jumpAttackParringExistTime;
    public float[] AlbowAttackRots => _albowAttackRots;
    public Vector3[] AlbowAttackAddPos => _albowAttackAddPos;
    public float[] AlbowAttackParringTimes => _albowAttackParringTimes;
    public float AlbowAttackParringExistTime => _albowAttackParringExistTime;
    public float[] ComboAttackRots=> _comboAttackRots;
    public Vector3[] ComboAttackAddPos => _comboAttackAddPos;
    public float[] ComboAttackParringTimes => _comboAttackParringTimes;
    public float ComboAttackParringExistTime => _comboAttackParringExistTime;
    public float StunTime => _stunTime;
}
