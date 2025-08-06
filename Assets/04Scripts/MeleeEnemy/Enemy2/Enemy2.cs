using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy2State
{
    Idle, Walk, AttackStance, Attack, Damaged, Stuned, Die
}
public class Enemy2 : BaseObject
{
    public State<Enemy2>[] _states;
    public StateMachine<Enemy2> _stateMachine;

    [SerializeField] private Enemy2Data _data;
    [SerializeField] private Transform _handlerTransform;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    private GameObject _target;
    private E2StunHandler _stunHandler;
    private E2AttackTimeHandler _attackTimeHandler;
    private E2AvoidHandler _avoidHandler;
    private E2DamageHandler _damageHandler;
    private E2ExplosionHandler _explosionHandler;
    private E2JudgeAttackHandler _judgeAttackHandler;
    private E2SoundHandler _soundHandler;

    public Transform HandlerTransform => _handlerTransform;
    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public E2StunHandler StunHandler => _stunHandler;
    public E2AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public E2AvoidHandler AvoidHandler => _avoidHandler;
    public E2DamageHandler DamageHandler => _damageHandler;
    public E2ExplosionHandler ExplosionHandler => _explosionHandler;
    public E2JudgeAttackHandler JudgeAttackHandler => _judgeAttackHandler;
    public E2SoundHandler SoundHandler => _soundHandler;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        _stunHandler = _handlerTransform.GetComponent<E2StunHandler>();
        _attackTimeHandler = _handlerTransform.GetComponent<E2AttackTimeHandler>();
        _avoidHandler = _handlerTransform.GetComponent<E2AvoidHandler>();
        _damageHandler = _handlerTransform.GetComponent<E2DamageHandler>();
        _explosionHandler = _handlerTransform.GetComponent<E2ExplosionHandler>();
        _judgeAttackHandler = _handlerTransform.GetComponent<E2JudgeAttackHandler>();
        _soundHandler = _handlerTransform.GetComponent<E2SoundHandler>();

        _stunHandler.Initialize(this);
        _attackTimeHandler.Initialize(_data.MinWaitTime, _data.MaxWaitTime);
        _avoidHandler.Initialize(this, _data.MinDamagedAvoidCount, _data.MaxDamagedAvoidCount, _data.MinAttackAvoidCount, _data.MaxAttackAvoidCount);
        _damageHandler.Initialize(this, _data.MaxHealth);
        _explosionHandler.Initialize(_data.ExplosionPrefab);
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
        _states = new State<Enemy2>[7];
        _states[(int)Enemy2State.Idle] = new E2IdleState();
        _states[(int)Enemy2State.Walk] = new E2WalkState(_data.WalkSpeed, _data.MoveToAttackStanceDistance);
        _states[(int)Enemy2State.AttackStance] = new E2AttackStanceState(_data.AttackStanceSpeed, _data.AttackDistance, _data.AttackStanceToWalkDistance);
        _states[(int)Enemy2State.Attack] = new E2AttackState(_data.MaxTime, _data.ParringExistTime, _data.Attack0Rot, _data.Attack0AddPos, _data.Attack1Rot, _data.Attack1AddPos);
        _states[(int)Enemy2State.Damaged] = new E2DamagedState();
        _states[(int)Enemy2State.Stuned] = new E2StunedState(_data.StunTime);
        _states[(int)Enemy2State.Die] = new E2DieState();

        _stateMachine = new StateMachine<Enemy2>();
        _stateMachine.SetUp(this, _states[(int)Enemy2State.Walk]);
    }

    public override void Updated()
    {
        _stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        _stateMachine.FixedExecute();
    }

    public void ChangeState(Enemy2State newState)
    {
        _stateMachine.ChangeState(_states[(int)newState]);
    }
}