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
    [SerializeField] private B1DamageHandler _damageHandler;

    private void Awake()
    {
        Enemy = GetComponent<Boss1>();
    }

    public void ChangeToAttackStance()
    {
        if (Enemy.Boss1Phaze == Boss1Phaze.Phaze1)
            Enemy.ChangeState(Boss1State.Phaze1AttackStance);
        else if (Enemy.Boss1Phaze == Boss1Phaze.Phaze2)
            Enemy.ChangeState(Boss1State.Phaze2AttackStance);
    }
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
