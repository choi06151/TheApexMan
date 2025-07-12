using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2AnimationEvent : MonoBehaviour
{
    public Enemy2 Enemy;
    private E2DamageHandler _damageHandler;

    private void Awake()
    {
        Enemy = GetComponent<Enemy2>();
        _damageHandler = transform.GetChild(1).GetComponent<E2DamageHandler>();
    }

    public void ChangeToAttackStance()
    {
        if (!_damageHandler.IsDead)
        {
            Enemy.ChangeState(Enemy2State.AttackStance);
        }
    }
    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy2State.Walk);
    }
}
