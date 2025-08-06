using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy4State
{
    Idle, Fly, VibrateBeforeAttack, Die
}
public class Enemy4 : BaseObject
{
    public State<Enemy4>[] states;
    public StateMachine<Enemy4> stateMachine;

    [SerializeField] private Enemy4Data _data;
    [SerializeField] private Transform _handlerTransform;

    private NavMeshAgent _navMeshAgent;
    private GameObject _target;
    private E4ExplosionHandler _explosionHandler;
    private E4DamageHandler _damageHandler;
    private E4SoundHandler _soundHandler;

    public Transform HandlerTransform => _handlerTransform;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public E4ExplosionHandler ExplosionHandler => _explosionHandler;
    public E4DamageHandler DamageHandler => _damageHandler;
    public E4SoundHandler SoundHandler => _soundHandler;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();

        _explosionHandler = _handlerTransform.GetComponent<E4ExplosionHandler>();
        _damageHandler = _handlerTransform.GetComponent<E4DamageHandler>();
        _soundHandler = _handlerTransform.GetComponent<E4SoundHandler>();

        _explosionHandler.Initialize(_data.ExplosionPrefab);
        _damageHandler.Initialize(this, _data.MaxHealth);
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
        states = new State<Enemy4>[4];
        states[(int)Enemy4State.Idle] = new E4IdleState();
        states[(int)Enemy4State.Fly] = new E4FlyState(_data.FlyHeight,_data.FlyNormalSpeed,_data.FlySlowSpeed,_data.FlyPitchLerpDuration, _data.MoveToAttackStanceDistance);
        states[(int)Enemy4State.VibrateBeforeAttack] = new E4VibrateBeforeAttackState(_data.VibrateDuration,_data.VibrateMaxPosAmplitude,_data.VibrateMaxRotAmplitude,_data.VibrateMaxSpeed,_data.VibrateAccelerationPower,_data.VibrateTargetY);
        states[(int)Enemy4State.Die] = new E4DieState(_data.DieVibrateDuration, _data.DieFallDuration, _data.DieTiltMinAngle, _data.DieTiltMaxAngle, _data.DieSideMoveMin, _data.DieSideMoveMax);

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