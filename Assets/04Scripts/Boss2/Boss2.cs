using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Playables;

public enum Boss2Phaze
{
    Phaze1, Phaze2
}
public enum Boss2State
{
    Idle, Walk, AttackStance, Phaze1Attack, PhazeChange, Phaze2Attack, Damaged, Stuned, Die
}
public class Boss2 : BaseObject
{
    public State<Boss2>[] _states;
    public StateMachine<Boss2> _stateMachine;

    [SerializeField] private Boss2Data _data;
    [SerializeField] private Transform _handlerTransform;
    [SerializeField] private ParticleSystem _topParticleSystem;
    [SerializeField] private ParticleSystem _lowParticleSystem;

    private Animator _animator;
    private NavMeshAgent _navMeshAgent;

    private GameObject _target;
    private B2StunHandler _stunHandler;
    private B2AttackTimeHandler _attackTimeHandler;
    private B2AvoidHandler _avoidHandler;
    private B2DamageHandler _damageHandler;
    private B2JudgeAttackHandler _judgeAttackHandler;
    private B2WeaponParticleHandler _weaponParticleHandler;
    private B2SoundHandler _soundHandler;
    private Boss2Phaze _boss2Phaze;

    public Transform HandlerTransform => _handlerTransform;
    public Animator Animator => _animator;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public GameObject Target => _target;
    public B2StunHandler StunHandler => _stunHandler;
    public B2AttackTimeHandler AttackTimeHandler => _attackTimeHandler;
    public B2AvoidHandler AvoidHandler => _avoidHandler;
    public B2DamageHandler DamageHandler => _damageHandler;
    public B2JudgeAttackHandler JudgeAttackHandler => _judgeAttackHandler;
    public B2WeaponParticleHandler WeaponParticleHandler => _weaponParticleHandler;
    public B2SoundHandler SoundHandler => _soundHandler;
    public Boss2Phaze Boss2Phaze => _boss2Phaze;

    protected override void Awake()
    {
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();

        _stunHandler = _handlerTransform.GetComponent<B2StunHandler>();
        _attackTimeHandler = _handlerTransform.GetComponent<B2AttackTimeHandler>();
        _avoidHandler = _handlerTransform.GetComponent<B2AvoidHandler>();
        _damageHandler = _handlerTransform.GetComponent<B2DamageHandler>();
        _judgeAttackHandler = _handlerTransform.GetComponent<B2JudgeAttackHandler>();
        _weaponParticleHandler = _handlerTransform.GetComponent<B2WeaponParticleHandler>();
        _soundHandler = _handlerTransform.GetComponent<B2SoundHandler>();

        _stunHandler.Initialize(this);
        _attackTimeHandler.Initialize(_data.MinAttackCoolTime, _data.MaxAttackCoolTime);
        _avoidHandler.Initialize(this, _data.MinDamagedAvoidCount, _data.MaxDamagedAvoidCount);
        _damageHandler.Initialize(this,_data.MaxHealth);
        _weaponParticleHandler.Initialize(_topParticleSystem, _lowParticleSystem);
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
        _states = new State<Boss2>[9];
        _states[(int)Boss2State.Idle] = new B2IdleState();
        _states[(int)Boss2State.Walk] = new B2WalkState(_data.WalkSpeed, _data.MoveToAttackStanceDistance, _data.MinCircleDistance, _data.MaxCircleDistance, _data.ChangeTime);
        _states[(int)Boss2State.AttackStance] = new B2AttackStanceState(_data.AttackStanceSpeed, _data.AttackDistance, _data.AttackStanceToWalkDistance, _data.PauseTime, _data.MoveTime);
        _states[(int)Boss2State.Phaze1Attack] = new B2Phaze1AttackState(_data.Phaze1AttackParringExistTime,_data.Phaze1AttackRot,_data.Phaze1AttackAddPos,
            _data.MoveFrontTime,_data.MoveBackTime,_data.WaitAttackTime,_data.WaitAfterAttackTime,_data.WaitAfterAttackRotateSpeed,_data.MinBackMoveAngle,
                _data.MaxBackMoveAngle,_data.FrontMoveDistance,_data.BackMoveDistance);
        _states[(int)Boss2State.PhazeChange] = new B2PhazeChangeState(_data.ChangeDelay);
        _states[(int)Boss2State.Phaze2Attack] = new B2Phaze2AttackState(_data.Phaze2AttackParringExistTime,_data.Phaze2AttackAddPos,_data.RotateSpeed, _data.AttackRepeatCount,_data.WaitBeforeTeleport,_data.WaitAfterTeleport, _data.StunDistance);

        _states[(int)Boss2State.Damaged] = new B2DamagedState();
        _states[(int)Boss2State.Stuned] = new B2StunedState(_data.StunTime);
        _states[(int)Boss2State.Die] = new B2DieState();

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