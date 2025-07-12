using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1AnimationEvent : MonoBehaviour
{
    public Enemy1 Enemy;
    private E1DamageHandler _damageHandler;

    private void Awake()
    {
        Enemy = GetComponent<Enemy1>();
        _damageHandler = transform.GetChild(1).GetComponent<E1DamageHandler>();
    }

    public void ChangeToAttackStance()
    {
        if (!_damageHandler.IsDead)
        {
            Enemy.ChangeState(Enemy1State.AttackStance);
        }
    }
    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy1State.Walk);
    }
}
