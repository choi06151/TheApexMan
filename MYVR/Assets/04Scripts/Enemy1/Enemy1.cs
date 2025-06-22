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
        states = new State<Enemy1>[6];
        states[(int)Enemy1State.Idle] = new IdleState();
        states[(int)Enemy1State.Walk] = new WalkState();
        states[(int)Enemy1State.AttackStance] = new AttackStanceState();
        states[(int)Enemy1State.Attack] = new AttackState();
        states[(int)Enemy1State.Damaged] = new DamagedState();
        states[(int)Enemy1State.Stuned] = new StunedState();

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