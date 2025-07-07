using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2AnimationEvent : MonoBehaviour
{
    public Boss2 Enemy;

    private void Awake()
    {
        Enemy = GetComponent<Boss2>();
    }

    public void ChangeToAttackStance() => Enemy.ChangeState(Boss2State.AttackStance);
}
