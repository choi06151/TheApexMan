using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Boss2Phaze
{
    Phaze1, Phaze2
}
public enum Boss2State
{
    Idle, Walk, AttackStance, Phaze1Attack, PhazeChange, Phaze2Attack, Damaged, Stuned
}
public class Boss2 : BaseObject
{
    public State<Boss2>[] _states;
    public StateMachine<Boss2> _stateMachine;

    //[SerializeField] private Boss2Data _data;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    [SerializeField] private GameObject _target;
    private B2StunHandler _stunHandler;
    private B2AttackTimeHandler _attackTimeHandler;
    private B2AvoidHandler _avoidHandler;
    private B2DamageHandler _damageHandler;
    private Boss2Phaze _boss2Phaze;

    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public B2StunHandler StunHandler => _stunHandler;
    public B2AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public B2AvoidHandler AvoidHandler => _avoidHandler;
    public B2DamageHandler DamageHandler => _damageHandler;
    public Boss2Phaze Boss2Phaze => _boss2Phaze;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        Transform handlerTransform = transform.GetChild(1);
        _stunHandler = handlerTransform.GetComponent<B2StunHandler>();
        _attackTimeHandler = handlerTransform.GetComponent<B2AttackTimeHandler>();
        _avoidHandler = handlerTransform.GetComponent<B2AvoidHandler>();
        _damageHandler = handlerTransform.GetComponent<B2DamageHandler>();

        _stunHandler.Initialize(this);
        _attackTimeHandler.Initialize(5f,10f);//(_data.MinWaitTime, _data.MaxWaitTime);
        _avoidHandler.Initialize(this, 100,101,100,101);//(this, _data.MinDamagedAvoidCount, _data.MaxDamagedAvoidCount, _data.MinAttackAvoidCount, _data.MaxAttackAvoidCount);
        _damageHandler.Initialize(this, 100);//(_data.MaxHealth);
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
        _states = new State<Boss2>[8];
        _states[(int)Boss2State.Idle] = new B2IdleState();
        _states[(int)Boss2State.Walk] = new B2WalkState();
        _states[(int)Boss2State.AttackStance] = new B2AttackStanceState();
        _states[(int)Boss2State.Phaze1Attack] = new B2Phaze1AttackState();
        _states[(int)Boss2State.PhazeChange] = new B2PhazeChangeState();
        _states[(int)Boss2State.Phaze2Attack] = new B2Phaze2AttackState();
        _states[(int)Boss2State.Damaged] = new B2DamagedState();
        _states[(int)Boss2State.Stuned] = new B2StunedState(1);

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

    public void SetBossPhaze(Boss2Phaze bossPhaze)
    {
        _boss2Phaze = bossPhaze;
    }
}