using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E2AnimationEvent : MonoBehaviour
{
    public Enemy2 Enemy;

    private void Awake()
    {
        Enemy = GetComponent<Enemy2>();
    }

    public void ChangeToAttackStance() => Enemy.ChangeState(Enemy2State.AttackStance);
    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy2State.Walk);
    }
}
