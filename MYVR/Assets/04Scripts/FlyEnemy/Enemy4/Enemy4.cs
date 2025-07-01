using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy4State
{
    Idle, Fly, VibrateBeforeAttack
}
public class Enemy4 : BaseObject
{
    public State<Enemy4>[] states;
    public StateMachine<Enemy4> stateMachine;

    public float moveToAttackStanceDistance;

    private NavMeshAgent _navMeshAgent;
    private GameObject _target;

    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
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
        states = new State<Enemy4>[3];
        states[(int)Enemy4State.Idle] = new E4IdleState();
        states[(int)Enemy4State.Fly] = new E4FlyState();
        states[(int)Enemy4State.VibrateBeforeAttack] = new E4VibrateBeforeAttackState();

        stateMachine = new StateMachine<Enemy4>();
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

    public void ChangeState(Enemy4State newState)
    {
        stateMachine.ChangeState(states[(int)newState]);
    }
}