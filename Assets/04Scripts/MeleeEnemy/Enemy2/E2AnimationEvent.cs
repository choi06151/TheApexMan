using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2AnimationEvent : MonoBehaviour
{
    public Enemy2 Enemy;
    private E2DamageHandler _damageHandler;
    private E2JudgeAttackHandler _judgeAttackHandler;

    private void Awake()
    {
        Enemy = GetComponent<Enemy2>();
        Transform handlerTransform = transform.GetChild(1);
        _damageHandler = handlerTransform.GetComponent<E2DamageHandler>();
        _judgeAttackHandler = handlerTransform.GetComponent<E2JudgeAttackHandler>();
    }

    public void ChangeToAttackStance()
    {
        if (!_damageHandler.IsDead)
        {
            Enemy.ChangeState(Enemy2State.AttackStance);
        }
    }

    public void SetIsAttacking() => _judgeAttackHandler.SetIsAttacking();
    public void ResetIsAttacking() => _judgeAttackHandler.ResetIsAttacking();

    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy2State.Walk);
    }
}
