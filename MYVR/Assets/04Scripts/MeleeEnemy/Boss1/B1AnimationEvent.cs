using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1AnimationEvent : MonoBehaviour
{
    public Boss1 Enemy;

    private void Awake()
    {
        Enemy = GetComponent<Boss1>();
    }

    public void ChangeToAttackStance() => Enemy.ChangeState(Boss1State.AttackStance);
    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Boss1State.Walk);
    }
}
