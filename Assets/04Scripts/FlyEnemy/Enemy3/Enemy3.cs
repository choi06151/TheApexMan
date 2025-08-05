using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Enemy3State
{
    Idle, Fly, MoveDownBeforeAttackStance, AttackStance, Attack, Die
}

public class Enemy3 : BaseObject
{
    public State<Enemy3>[] states;
    public StateMachine<Enemy3> stateMachine;

    [SerializeField] private Enemy3Data _data;
    [SerializeField] private Transform _handlerTransform;

    private NavMeshAgent _navMeshAgent;
    private GameObject _target;
    private E3ExplosionHandler _explosionHandler;
    private E3ShootHandler _shootHandler;
    private E3DamageHandler _damageHandler;
    private E3JudgeAttackHandler _judgeAttackHandler;
    private E3SoundHandler _soundHandler;

    public Transform HandlerTransform => _handlerTransform;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public E3ShootHandler ShootHandler => _shootHandler;
    public E3ExplosionHandler ExplosionHandler => _explosionHandler;
    public E3DamageHandler DamageHandler => _damageHandler;
    public E3JudgeAttackHandler JudgeAttackHandler => _judgeAttackHandler;
    public E3SoundHandler SoundHandler => _soundHandler;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();

        _shootHandler = _handlerTransform.GetComponent<E3ShootHandler>();
        _explosionHandler = _handlerTransform.GetComponent<E3ExplosionHandler>();
        _damageHandler = _handlerTransform.GetComponent<E3DamageHandler>();
        _judgeAttackHandler = _handlerTransform.GetComponent<E3JudgeAttackHandler>();
        _soundHandler = _handlerTransform.gameObject.GetComponent<E3SoundHandler>();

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
        states = new State<Enemy3>[6];
        states[(int)Enemy3State.Idle] = new E3IdleState();
        states[(int)Enemy3State.Fly] = new E3FlyState(_data.MoveToAttackStanceDistance,_data.CustomFlyingY,_data.ZigzagAmplitude,
            _data.ZigzagFrequency, _data.MaxRollAngle, _data.PitchAngle,_data.PreTurnDelay,_data.SlowSpeed,_data.NormalSpeed,_data.Damping);
        states[(int)Enemy3State.AttackStance] = new E3AttackStanceState(_data.OrbitSpeed,_data.OrbitHeightAmplitude,_data.OrbitHeightFrequency,_data.OrbitMaxRollAngle,
            _data.OrbitMaxPitchAngle,_data.OrbitEnterLerpTime, _data.OrbitExitLerpTime,_data.OrbitSlowdownDuration,_data.OrbitRepeatCountMin,
                _data.OrbitRepeatCountMax,_data.OrbitDurationMin,_data.OrbitDurationMax,_data.OrbitRadiusMin,_data.OrbitRadiusMax);
        states[(int)Enemy3State.MoveDownBeforeAttackStance] = new E3MoveDownBeforeAttackStanceState(_data.MoveDownDuration, _data.MoveDownHeight, _data.RotateToTargetSpeed);
        states[(int)Enemy3State.Attack] = new E3AttackState(_data.AttackMaxTime,_data.AttackKnockbackDistance,_data.AttackKnockbackDuration,
            _data.AttackAfterDelay,_data.AttackWobbleAmplitude,_data.AttackWobbleFrequency,_data.AttackTargetOffset);
        states[(int)Enemy3State.Die] = new E3DieState(_data.DieVibrateDuration,_data.DieFallDuration,_data.DieTiltMinAngle,_data.DieTiltMaxAngle,_data.DieSideMoveMin,_data.DieSideMoveMax);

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