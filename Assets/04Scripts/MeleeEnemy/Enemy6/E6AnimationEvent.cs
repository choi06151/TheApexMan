using UnityEngine;

public class E6AnimationEvent : MonoBehaviour
{
    public Enemy6 Enemy;
    private E6JudgeAttackHandler _judgeAttackHandler;
    private E6DamageHandler _damageHandler;

    private void Awake()
    {
        Enemy = GetComponent<Enemy6>();

        Transform handlerTransform = transform.GetChild(1);
        _damageHandler = handlerTransform.GetComponent<E6DamageHandler>();
        _judgeAttackHandler = handlerTransform.GetComponent<E6JudgeAttackHandler>();
    }

    public void ChangeToAttackStance()
    {
        if (!_damageHandler.IsDead)
        {
            Enemy.ChangeState(Enemy6State.AttackStance);
        }
    }

    public void SetIsAttacking() => _judgeAttackHandler.SetIsAttacking();
    public void ResetIsAttacking() => _judgeAttackHandler.ResetIsAttacking();

    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy6State.Walk);
    }
}