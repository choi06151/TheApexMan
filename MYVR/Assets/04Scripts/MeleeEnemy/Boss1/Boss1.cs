using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Boss1State
{
    Idle, Walk, AttackStance, Shoot, Roll, JumpAttack, AlbowAttack, Attack, Damaged, Stuned
}
public class Boss1 : BaseObject
{
    public State<Boss1>[] _states;
    public StateMachine<Boss1> _stateMachine;

    [SerializeField] private Boss1Data _data;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    [SerializeField] private GameObject _target;
    [SerializeField] private Transform _rifleShootPos;
    private B1StunHandler _stunHandler;
    private B1AttackTimeHandler _attackTimeHandler;
    private B1AvoidHandler _avoidHandler;
    private B1DamageHandler _damageHandler;
    private B1ShootHandler _shootHandler;
    
    public Transform RifleShootPos => _rifleShootPos;
    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public B1StunHandler StunHandler => _stunHandler;
    public B1AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public B1AvoidHandler AvoidHandler => _avoidHandler;
    public B1DamageHandler DamageHandler => _damageHandler;
    public B1ShootHandler ShootHandler => _shootHandler;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        Transform handlerTransform = transform.GetChild(1);
        _stunHandler = handlerTransform.GetComponent<B1StunHandler>();
        _attackTimeHandler = handlerTransform.GetComponent<B1AttackTimeHandler>();
        _avoidHandler = handlerTransform.GetComponent<B1AvoidHandler>();
        _damageHandler = handlerTransform.GetComponent<B1DamageHandler>();
        _shootHandler = handlerTransform.GetComponent<B1ShootHandler>();
        
        _stunHandler.Initialize(this);
        _attackTimeHandler.Initialize(_data.MinWaitTime, _data.MaxWaitTime);
        _avoidHandler.Initialize(this, _data.MinDamagedAvoidCount, _data.MaxDamagedAvoidCount, _data.MinAttackAvoidCount, _data.MaxAttackAvoidCount);
        _damageHandler.Initialize(_data.MaxHealth);
        _shootHandler.Initialize(_data.BulletPrefab);
    }

    private void Start()
    {
        SetUp();
    }

    public void Initialize(GameObject target)
    {
        this._target = target;
    }

    public override void SetUp()
    {
        _states = new State<Boss1>[8];
        _states[(int)Boss1State.Idle] = new B1IdleState();
        _states[(int)Boss1State.Walk] = new B1WalkState(_data.WalkSpeed, _data.MoveToAttackStanceDistance);
        _states[(int)Boss1State.AttackStance] = new B1AttackStanceState(_data.AttackStanceSpeed, _data.AttackDistance, _data.AttackStanceToWalkDistance);
        _states[(int)Boss1State.Shoot] = new B1ShootState(_data.ShootParringExistTime, _data.StandShootDelay, _data.KneelShootDelay, _data.MinRepeatCount, _data.MaxRepeatCount, _data.ShootDelay);
        _states[(int)Boss1State.Roll] = new B1RollState();
        _states[(int)Boss1State.JumpAttack] = new B1JumpAttackState(_data.JumpAttackFirstRot, _data.JumpAttackFirstAddPos, _data.JumpAttackSecondRot, _data.JumpAttackSecondAddPos, _data.JumpAttackThirdRots, _data.JumpAttackThirdAddPos, _data.JumpAttackFourthRots, _data.JumpAttackFourthAddPos, _data.JumpAttackParringExistTime);
        _states[(int)Boss1State.AlbowAttack] = new B1AlbowAttackState(_data.AlbowAttackRots, _data.AlbowAttackAddPos, _data.AlbowAttackParringTimes, _data.AlbowAttackParringExistTime);
        _states[(int)Boss1State.Attack] = new B1AttackState(_data.ComboAttackRots, _data.ComboAttackAddPos, _data.ComboAttackParringTimes, _data.ComboAttackParringExistTime);
        //_states[(int)Boss1State.Damaged] = new B1DamagedState();
        //_states[(int)Boss1State.Stuned] = new B1StunedState(_data.StunTime);

        _stateMachine = new StateMachine<Boss1>();
        _stateMachine.SetUp(this, _states[(int)Boss1State.Idle]);
    }

    public override void Updated()
    {
        _stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        _stateMachine.FixedExecute();
    }

    public void ChangeState(Boss1State newState)
    {
        _stateMachine.ChangeState(_states[(int)newState]);
    }
}