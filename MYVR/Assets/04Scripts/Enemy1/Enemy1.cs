using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy1State
{
    Idle, Walk, AttackStance, Attack, Damaged, Stuned 
}
public class Enemy1 : BaseObject
{
    public State<Enemy1>[] states;
    public StateMachine<Enemy1> stateMachine;

    public float moveToAttackStanceDistance;
    public float AttackStanceToMoveDistance;
    public float attackDistance;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    private GameObject _target;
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

        Transform handlerTransform = transform.GetChild(1);
        _stunHandler = handlerTransform.GetComponent<E1StunHandler>();
        _attackTimeHandler = handlerTransform.GetComponent<E1AttackTimeHandler>();
        _avoidHandler = handlerTransform.GetComponent<E1AvoidHandler>();
        _damageHandler = handlerTransform.GetComponent<E1DamageHandler>();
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
        states = new State<Enemy1>[6];
        states[(int)Enemy1State.Idle] = new E1IdleState();
        states[(int)Enemy1State.Walk] = new E1WalkState();
        states[(int)Enemy1State.AttackStance] = new E1AttackStanceState();
        states[(int)Enemy1State.Attack] = new E1AttackState();
        states[(int)Enemy1State.Damaged] = new E1DamagedState();
        states[(int)Enemy1State.Stuned] = new E1StunedState();

        stateMachine = new StateMachine<Enemy1>();
        stateMachine.SetUp(this, states[(int)Enemy1State.Idle]);
    }

    public override void Updated()
    {
        stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        stateMachine.FixedExecute();
    }

    public void ChangeState(Enemy1State newState)
    {
        stateMachine.ChangeState(states[(int)newState]);
    }
}