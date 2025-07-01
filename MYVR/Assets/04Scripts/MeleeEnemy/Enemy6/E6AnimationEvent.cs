using UnityEngine;

public class E6AnimationEvent : MonoBehaviour
{
    public Enemy6 Enemy;

    private void Awake()
    {
        Enemy = GetComponent<Enemy6>();
    }

    public void ChangeToAttackStance() => Enemy.ChangeState(Enemy6State.AttackStance);
    public void DoRunAndRoll()
    {
        Destroy(Enemy.GetComponent<Rigidbody>());
        Enemy.ChangeState(Enemy6State.Walk);
    }
}