using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2AnimationEvent : MonoBehaviour
{
    public Boss2 Enemy;
    private B2JudgeAttackHandler _judgeAttackHandler;

    private void Awake()
    {
        Enemy = GetComponent<Boss2>();

        Transform handlerTransform = transform.GetChild(1);
        _judgeAttackHandler = handlerTransform.GetComponent<B2JudgeAttackHandler>();
    }

    public void ChangeToAttackStance() => Enemy.ChangeState(Boss2State.AttackStance);

    public void SetIsAttacking() => _judgeAttackHandler.SetIsAttacking();
    public void ResetIsAttacking() => _judgeAttackHandler.ResetIsAttacking();
}
