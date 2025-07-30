using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2JudgeAttackHandler : MonoBehaviour, IJudgeAttackable
{
    private bool _isAttacking;
    public bool IsAttacking => _isAttacking;

    public void SetIsAttacking() => _isAttacking = true;
    public void ResetIsAttacking() => _isAttacking = false;
}
