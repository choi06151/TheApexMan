using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy6State
{
    Idle, Walk, AttackStance, Attack, Damaged, Stuned, Die
}
public class Enemy6 : BaseObject
{
    public State<Enemy6>[] _states;
    public StateMachine<Enemy6> _stateMachine;

    [SerializeField] private Enemy6Data _data;
    [SerializeField] private Transform _handlerTransform;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    private GameObject _target;
    private E6StunHandler _stunHandler;
    private E6AttackTimeHandler _attackTimeHandler;
    private E6AvoidHandler _avoidHandler;
    private E6DamageHandler _damageHandler;
    private E6ExplosionHandler _explosionHandler;
    private E6JudgeAttackHandler _judgeAttackHandler;
    private E6SoundHandler _soundHandler;

    public Transform HandlerTransform => _handlerTransform;
    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public E6StunHandler StunHandler => _stunHandler;
    public E6AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public E6AvoidHandler AvoidHandler => _avoidHandler;
    public E6DamageHandler DamageHandler => _damageHandler;
    public E6ExplosionHandler ExplosionHandler => _explosionHandler;
    public E6JudgeAttackHandler JudgeAttackHandler => _judgeAttackHandler;
    public E6SoundHandler SoundHandler => _soundHandler;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        _stunHandler = _handlerTransform.GetComponent<E6StunHandler>();
        _attackTimeHandler = _handlerTransform.GetComponent<E6AttackTimeHandler>();
        _avoidHandler = _handlerTransform.GetComponent<E6AvoidHandler>();
        _damageHandler = _handlerTransform.GetComponent<E6DamageHandler>();
        _explosionHandler = _handlerTransform.GetComponent<E6ExplosionHandler>();
        _judgeAttackHandler = _handlerTransform.GetComponent<E6JudgeAttackHandler>();
        _soundHandler = _handlerTransform.GetComponent<E6SoundHandler>();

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
        _states = new State<Enemy6>[7];
        _states[(int)Enemy6State.Idle] = new E6IdleState();
        _states[(int)Enemy6State.Walk] = new E6WalkState(_data.WalkSpeed, _data.MoveToAttackStanceDistance);
        _states[(int)Enemy6State.AttackStance] = new E6AttackStanceState(_data.AttackStanceSpeed, _data.AttackDistance, _data.AttackStanceToWalkDistance);
        _states[(int)Enemy6State.Attack] = new E6AttackState(_data.MaxTime, _data.ParringExistTime, _data.Attack0Rot, _data.Attack0AddPos, _data.Attack2Rot, _data.Attack2AddPos,
            _data.Attack1FirstRot, _data.Attack1FirstAddPos, _data.Attack1SecondRot, _data.Attack1SecondAddPos);
        _states[(int)Enemy6State.Damaged] = new E6DamagedState();
        _states[(int)Enemy6State.Stuned] = new E6StunedState(_data.StunTime);
        _states[(int)Enemy6State.Die] = new E6DieState();

        _stateMachine = new StateMachine<Enemy6>();
        _stateMachine.SetUp(this, _states[(int)Enemy6State.Walk]);
    }

    public override void Updated()
    {
        _stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        _stateMachine.FixedExecute();
    }

    public void ChangeState(Enemy6State newState)
    {
        _stateMachine.ChangeState(_states[(int)newState]);
    }
}