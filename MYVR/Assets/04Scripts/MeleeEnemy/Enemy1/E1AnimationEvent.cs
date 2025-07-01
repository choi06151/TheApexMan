using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1AnimationEvent : MonoBehaviour
{
    public Enemy1 Enemy;

    private void Awake()
    {
        Enemy = GetComponent<Enemy1>();
    }

    public void ChangeToAttackStance() => Enemy.ChangeState(Enemy1State.AttackStance);
    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy1State.Walk);
    }
}
