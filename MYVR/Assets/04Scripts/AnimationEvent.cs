using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEvent : MonoBehaviour
{
    public Enemy Enemy;

    private void Awake()
    {
        Enemy = GetComponent<Enemy>();
    }

    public void ChangeToAttackStance() => Enemy.ChangeState(EnemyState.AttackStance);
    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(EnemyState.Walk);
    }
    public void ResetAvoidStack() => Enemy.IsAvoid = false;
}
