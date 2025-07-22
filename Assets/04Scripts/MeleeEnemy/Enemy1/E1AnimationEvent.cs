using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1AnimationEvent : MonoBehaviour
{
    public Enemy1 Enemy;
    private E1DamageHandler _damageHandler;
    private E1JudgeAttackHandler _judgeAttackHandler;

    private void Awake()
    {
        Enemy = GetComponent<Enemy1>();

        Transform handlerTransform = transform.GetChild(1);
        _damageHandler = handlerTransform.GetComponent<E1DamageHandler>();
        _judgeAttackHandler = handlerTransform .GetComponent<E1JudgeAttackHandler>();
    }

    public void ChangeToAttackStance()
    {
        if (!_damageHandler.IsDead)
        {
            Enemy.ChangeState(Enemy1State.AttackStance);
        }
    }
    public void SetIsAttacking() => _judgeAttackHandler.SetIsAttacking();
    public void ResetIsAttacking() => _judgeAttackHandler.ResetIsAttacking();

    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy1State.Walk);
    }
}
