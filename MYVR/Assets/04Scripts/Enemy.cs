using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum EnemyState
{
    Idle, Walk, AttackStance, Attack, Damaged, Stuned 
}
public class Enemy : BaseObject
{
    public State<Enemy>[] states;
    public StateMachine<Enemy> stateMachine;

    public GameObject Target;
    public float moveToAttackStanceDistance;
    public float AttackStanceToMoveDistance;
    public float attackDistance;

    public Animator Animator;
    public NavMeshAgent NavMeshAgent;

    [SerializeField] public StunHandler StunHandler;
    [SerializeField] public AttackTimeHandler AttackTimeHandler;
    [SerializeField] public AvoidHandler AvoidHandler;
    [SerializeField] public DamageHandler DamageHandler;

    protected override void Awake()
    {
        NavMeshAgent = GetComponent<NavMeshAgent>();
        Animator = GetComponent<Animator>();
    }

    private void Start()
    {
        Target = Player.instance.gameObject;

        SetUp();
    }

    public override void SetUp()
    {
        states = new State<Enemy>[6];
        states[(int)EnemyState.Idle] = new IdleState();
        states[(int)EnemyState.Walk] = new WalkState();
        states[(int)EnemyState.AttackStance] = new AttackStanceState();
        states[(int)EnemyState.Attack] = new AttackState();
        states[(int)EnemyState.Damaged] = new DamagedState();
        states[(int)EnemyState.Stuned] = new StunedState();

        stateMachine = new StateMachine<Enemy>();
        stateMachine.SetUp(this, states[(int)EnemyState.Idle]);
    }

    public override void Updated()
    {
        stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        stateMachine.FixedExecute();
    }

    public void ChangeState(EnemyState newState)
    {
        stateMachine.ChangeState(states[(int)newState]);
    }
}