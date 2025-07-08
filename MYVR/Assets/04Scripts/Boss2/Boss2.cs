using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Boss2State
{
    Idle, Walk, AttackStance, Phaze1Attack ,Attack, Damaged
}
public class Boss2 : BaseObject
{
    public State<Boss2>[] _states;
    public StateMachine<Boss2> _stateMachine;

    //[SerializeField] private Boss2Data _data;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    [SerializeField] private GameObject _target;
    private E1StunHandler _stunHandler;
    private E1AttackTimeHandler _attackTimeHandler;
    private E1AvoidHandler _avoidHandler;
    private E1DamageHandler _damageHandler;

    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public E1StunHandler StunHandler => _stunHandler;
    public E1AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public E1AvoidHandler AvoidHandler => _avoidHandler;
    public E1DamageHandler DamageHandler => _damageHandler;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        //Transform handlerTransform = transform.GetChild(1);
        //_stunHandler = handlerTransform.GetComponent<E1StunHandler>();
        //_attackTimeHandler = handlerTransform.GetComponent<E1AttackTimeHandler>();
        //_avoidHandler = handlerTransform.GetComponent<E1AvoidHandler>();
        //_damageHandler = handlerTransform.GetComponent<E1DamageHandler>();

        //_stunHandler.Initialize(this);
        //_attackTimeHandler.Initialize(_data.MinWaitTime, _data.MaxWaitTime);
        //_avoidHandler.Initialize(this, _data.MinDamagedAvoidCount, _data.MaxDamagedAvoidCount, _data.MinAttackAvoidCount, _data.MaxAttackAvoidCount);
        //_damageHandler.Initialize(_data.MaxHealth);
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
        _states = new State<Boss2>[6];
        _states[(int)Boss2State.Idle] = new B2IdleState();
        _states[(int)Boss2State.Walk] = new B2WalkState();
        _states[(int)Boss2State.AttackStance] = new B2AttackStanceState();
        _states[(int)Boss2State.Phaze1Attack] = new B2Phaze1AttackState();
        _states[(int)Boss2State.Attack] = new B2AttackState();
        _states[(int)Boss2State.Damaged] = new B2DamagedState();

        _stateMachine = new StateMachine<Boss2>();
        _stateMachine.SetUp(this, _states[(int)Boss2State.Idle]);
    }

    public override void Updated()
    {
        _stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        _stateMachine.FixedExecute();
    }

    public void ChangeState(Boss2State newState)
    {
        _stateMachine.ChangeState(_states[(int)newState]);
    }
}