using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B1AnimationEvent : MonoBehaviour
{
    public Boss1 Enemy;
    public Transform RiflePutPos;
    public GameObject RifleObject;
    public Vector3 RifleRot = new Vector3(40, -85, 140);
    public Vector3 RiflePos = new Vector3(0.37f, 0.37f, 0.05f);

    private B1DamageHandler _damageHandler;
    private B1JudgeAttackHandler _judgeAttackHandler;

    private void Awake()
    {
        Enemy = GetComponent<Boss1>();
        Transform handlerTransform = transform.GetChild(1);
        _damageHandler = handlerTransform.GetComponent<B1DamageHandler>();
        _judgeAttackHandler = handlerTransform.GetComponent<B1JudgeAttackHandler>();
    }

    public void ChangeToAttackStance()
    {
        if(!_damageHandler.IsDead)
        {
            if (Enemy.Boss1Phaze == Boss1Phaze.Phaze1)
                Enemy.ChangeState(Boss1State.Phaze1AttackStance);
            else if (Enemy.Boss1Phaze == Boss1Phaze.Phaze2)
                Enemy.ChangeState(Boss1State.Phaze2AttackStance);
            else if (Enemy.Boss1Phaze == Boss1Phaze.PhazeChanging)
                return;
        }
    }

    public void SetIsAttacking() => _judgeAttackHandler.SetIsAttacking();
    public void ResetIsAttacking() => _judgeAttackHandler.ResetIsAttacking();

    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Boss1State.Phaze1Walk);
    }
    public void PutRifle()
    {
        RifleObject.transform.SetParent(RiflePutPos);
        RifleObject.transform.localPosition = RiflePos;
        RifleObject.transform.localRotation = Quaternion.Euler(RifleRot);
    }
}
