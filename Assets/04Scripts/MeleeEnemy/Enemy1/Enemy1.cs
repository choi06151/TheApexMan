using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy1State
{
    Idle, Walk, AttackStance, Attack, Damaged, Stuned, Die
}
public class Enemy1 : BaseObject
{
    public State<Enemy1>[] _states;
    public StateMachine<Enemy1> _stateMachine;

    [SerializeField] private Enemy1Data _data;
    [SerializeField] private Transform _handlerTransform;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    private GameObject _target;
    private E1StunHandler _stunHandler;
    private E1AttackTimeHandler _attackTimeHandler;
    private E1AvoidHandler _avoidHandler;
    private E1DamageHandler _damageHandler;
    private E1ExplosionHandler _explosionHandler;
    private E1JudgeAttackHandler _judgeAttackHandler;

    public Transform HandlerTransform => _handlerTransform;
    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public E1StunHandler StunHandler => _stunHandler;
    public E1AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public E1AvoidHandler AvoidHandler => _avoidHandler;
    public E1DamageHandler DamageHandler => _damageHandler;
    public E1ExplosionHandler ExplosionHandler => _explosionHandler;
    public E1JudgeAttackHandler JudgeAttackHandler => _judgeAttackHandler;

    public AudioSource BGM { get; private set; }
    public AudioSource SFX { get; private set; }

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        _stunHandler = _handlerTransform.GetComponent<E1StunHandler>();
        _attackTimeHandler = _handlerTransform.GetComponent<E1AttackTimeHandler>();
        _avoidHandler = _handlerTransform.GetComponent<E1AvoidHandler>();
        _damageHandler = _handlerTransform.GetComponent<E1DamageHandler>();
        _explosionHandler = _handlerTransform.GetComponent<E1ExplosionHandler>();
        _judgeAttackHandler = _handlerTransform.GetComponent<E1JudgeAttackHandler>();

        SFX = transform.GetChild(2).GetComponent<AudioSource>();
        BGM = transform.GetChild(3).GetComponent<AudioSource>();    
    }

    private void Start()
    {
        _stunHandler.Initialize(this);
        _attackTimeHandler.Initialize(_data.MinWaitTime, _data.MaxWaitTime);
        _avoidHandler.Initialize(this, _data.MinDamagedAvoidCount, _data.MaxDamagedAvoidCount, _data.MinAttackAvoidCount, _data.MaxAttackAvoidCount);
        _damageHandler.Initialize(this, _data.MaxHealth);
        _explosionHandler.Initialize(_data.ExplosionPrefab);

        SetUp();
    }

    public void Initialize(GameObject target, Enemy1Data data)
    {
        this._target = target;
        this._data = data;
    }

    public override void SetUp()
    {
        _states = new State<Enemy1>[7];
        _states[(int)Enemy1State.Idle] = new E1IdleState();
        _states[(int)Enemy1State.Walk] = new E1WalkState(_data.WalkSpeed, _data.MoveToAttackStanceDistance);
        _states[(int)Enemy1State.AttackStance] = new E1AttackStanceState(_data.AttackStanceSpeed, _data.AttackDistance, _data.AttackStanceToWalkDistance);
        _states[(int)Enemy1State.Attack] = new E1AttackState(_data.MaxTime, _data.ParringExistTime, _data.Attack0Rot, _data.Attack0AddPos, _data.Attack1Rot, _data.Attack1AddPos);
        _states[(int)Enemy1State.Damaged] = new E1DamagedState();
        _states[(int)Enemy1State.Stuned] = new E1StunedState(_data.StunTime);
        _states[(int)Enemy1State.Die] = new E1DieState();

        _stateMachine = new StateMachine<Enemy1>();
        _stateMachine.SetUp(this, _states[(int)Enemy1State.Walk]);
    }

    public override void Updated()
    {
        _stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        _stateMachine.FixedExecute();
    }

    public void ChangeState(Enemy1State newState)
    {
        _stateMachine.ChangeState(_states[(int)newState]);
    }
}