using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "E2Data", menuName = "EnemyData/Enemy2")]
public class Enemy2Data : ScriptableObject
{
    [Header("ExplosionHandler")]
    [SerializeField] private GameObject _explosionPrefab;

    [Header("AttackTimeHandlerData")]
    [SerializeField] private float _minWaitTime = 2f;                   //최소 공격 대기시간
    [SerializeField] private float _maxWaitTime = 5f;                   //최대 공격 대기시간

    [Header("AvoidHandlerData")]
    [SerializeField] private int _maxDamagedAvoidCount = 6;             //최대 피격 수(무적판정되기 위한)
    [SerializeField] private int _minDamagedAvoidCount = 2;             //최소 피격 수(무적판정되기 위한)
    [SerializeField] private int _maxAttackAvoidCount = 4;              //최대 공격 캔슬 수(무적판정되기 위한)
    [SerializeField] private int _minAttackAvoidCount = 2;              //최소 공격 캔슬 수(무적판정되기 위한)

    [Header("ManageData")]
    [SerializeField] private float _maxHealth = 999999f;                //최대체력
    [SerializeField] private float _moveToAttackStanceDistance = 4f;    //Walk->AttackStance 전환되는 거리
    [SerializeField] private float _attackStanceToWalkDistance = 6f;    //AttackStance->Walk 전환되는 거리
    [SerializeField] private float _attackDistance = 3f;                //AttackStance->Attack 전환되는 거리 (공격 사거리)
    [SerializeField] private float _walkSpeed = 3f;                     //Walk 이동속도
    [SerializeField] private float _attackStanceSpeed = 1f;             //AttackStance 이동속도

    [Header("AttackStateData")]
    [SerializeField] private float _maxTime = 0.5f;                     //Attack전환 후 공격 애니메이션 시전 전 대기시간
    [SerializeField] private float _parringExistTime = 1.0f;            //Attack전환 후 패링 지속시간
    [SerializeField] private float _attack0Rot = 15f;                                   //직선베기 패링 각도
    [SerializeField] private Vector3 _attack0AddPos = new Vector3(-0.1f, -0.7f, 0f);    //직선베기 위치 추가조정
    [SerializeField] private float _attack1Rot = -49f;                                  //사선베기 패링 각도
    [SerializeField] private Vector3 _attack1AddPos = new Vector3(0f, -0.7f, 0f);       //사선베기 위치 추가조정

    [Header("StunStateData")]
    [SerializeField] private float _stunTime = 2f;                      //스턴 지속 시간

    public GameObject ExplosionPrefab => _explosionPrefab;
    public float MinWaitTime => _minWaitTime;
    public float MaxWaitTime => _maxWaitTime;
    public int MaxDamagedAvoidCount => _maxDamagedAvoidCount;
    public int MinDamagedAvoidCount => _minDamagedAvoidCount;
    public int MaxAttackAvoidCount => _maxAttackAvoidCount;
    public int MinAttackAvoidCount => _minAttackAvoidCount;
    public float MaxHealth => _maxHealth;
    public float MoveToAttackStanceDistance => _moveToAttackStanceDistance;
    public float AttackStanceToWalkDistance => _attackStanceToWalkDistance;
    public float AttackDistance => _attackDistance;
    public float WalkSpeed => _walkSpeed;
    public float AttackStanceSpeed => _attackStanceSpeed;   
    public float MaxTime => _maxTime;
    public float ParringExistTime => _parringExistTime;
    public float Attack0Rot => _attack0Rot;
    public Vector3 Attack0AddPos => _attack0AddPos;
    public float Attack1Rot => _attack1Rot;
    public Vector3 Attack1AddPos => _attack1AddPos; 
    public float StunTime => _stunTime;
}
