using UnityEngine;

public class B2DamageHandler : MonoBehaviour, IDamageable, IHealthable
{
    private float _maxHealth;
    private float _curHealth;
    private bool _isDamaged;
    private bool _phaze2Entered = false;
    private bool _isDead = false; 

    private B2AvoidHandler _avoidHandler;
    private Boss2 _boss;

    public bool IsDamaged => _isDamaged;
    public bool IsDead => _isDead;
    public float CurHealth => _curHealth;

    private void Awake()
    {
        _avoidHandler = GetComponent<B2AvoidHandler>();
    }

    public void Initialize(Boss2 boss, float maxHealth)
    {
        _boss = boss;
        _maxHealth = maxHealth;
        _curHealth = _maxHealth;
        _phaze2Entered = false;
        _isDead = false; 
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            GetDamaged(10);
        }
    }

    public void ResetIsDamaged()
    {
        _isDamaged = false;
    }

    public void GetDamaged(float damage)
    {
        _curHealth -= damage;
        _curHealth = Mathf.Clamp(_curHealth, 0f, _maxHealth);

        if (!_phaze2Entered && _curHealth <= _maxHealth * 0.5f)
        {
            _phaze2Entered = true;
            _boss.SetBossPhaze(Boss2Phaze.Phaze2);
            _boss.ChangeState(Boss2State.PhazeChange);
            return;
        }

        if (_curHealth <= 0f && !_isDead)
        {
            _isDead = true;
            _boss.ChangeState(Boss2State.Die);
            return;
        }

        //if (!_avoidHandler.IsAvoid)
        //    _isDamaged = true;
    }
}
