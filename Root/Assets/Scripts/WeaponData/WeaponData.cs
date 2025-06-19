using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon Data", fileName = "WeaponData_")]
public class WeaponData : ScriptableObject
{
    public PlayerStatus.WeaponType type;

    [Header("공통 프리팹")]
    public GameObject prefab;               // 무기 프리팹

    [Header("왼손 오프셋")]
    public Vector3 leftPosOffset  = Vector3.zero;
    public Vector3 leftRotOffset  = Vector3.zero;   // Euler 각
    public Vector3 leftScale      = Vector3.one;

    [Header("오른손 오프셋")]
    public Vector3 rightPosOffset = Vector3.zero;
    public Vector3 rightRotOffset = Vector3.zero;
    public Vector3 rightScale     = Vector3.one;
}