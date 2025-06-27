using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy3State
{
    Idle, Fly, MoveDownBeforeAttackStance, AttackStance, Attack
}
public class Enemy3 : BaseObject
{
    public State<Enemy3>[] states;
    public StateMachine<Enemy3> stateMachine;

    public float moveToAttackStanceDistance;

    private E3ShootHandler _shootHandler;
    private NavMeshAgent _navMeshAgent;
    private GameObject _target;

    private E1AttackTimeHandler _attackTimeHandler;

    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public E1AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public E3ShootHandler ShootHandler => _shootHandler;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();

        Transform handlerTransform = transform.GetChild(0);
        _shootHandler = handlerTransform.GetComponent<E3ShootHandler>();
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
        states = new State<Enemy3>[5];
        states[(int)Enemy3State.Idle] = new E3IdleState();
        states[(int)Enemy3State.Fly] = new E3FlyState();
        states[(int)Enemy3State.AttackStance] = new E3AttackStanceState();
        states[(int)Enemy3State.MoveDownBeforeAttackStance] = new E3MoveDownBeforeAttackStanceState();
        states[(int)Enemy3State.Attack] = new E3AttackState();

        stateMachine = new StateMachine<Enemy3>();
        stateMachine.SetUp(this, states[(int)Enemy3State.Fly]);
    }

    public override void Updated()
    {
        stateMachine.Execute();
    }

    public override void FixedUpdated()
    {
        stateMachine.FixedExecute();
    }

    public void ChangeState(Enemy3State newState)
    {
        stateMachine.ChangeState(states[(int)newState]);
    }
}