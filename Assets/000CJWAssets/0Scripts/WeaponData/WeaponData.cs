using UnityEngine;

[CreateAssetMenu(menuName = "Game/Weapon Data", fileName = "WeaponData_")]
public class WeaponData : ScriptableObject
{
    public PlayerStatus.WeaponType type;

    [Header("공통 프리팹")]
    public GameObject prefab;               // 무기 프리팹
    public float damage;
    public Mesh mesh;
    public Vector3 displayPosOffset  = Vector3.zero;
    public Quaternion displayRotOffset  = Quaternion.Euler(0, 0, 0);   // Euler 각
    public Vector3  displayScale      = Vector3.one;
    [Header("왼손 오프셋")]
    public Vector3 leftPosOffset  = Vector3.zero;
    public Quaternion leftRotOffset  = Quaternion.Euler(0, 0, 0);   // Euler 각
    public Vector3 leftScale      = Vector3.one;

    [Header("오른손 오프셋")]
    public Vector3 rightPosOffset = Vector3.zero;
    public Quaternion rightRotOffset = Quaternion.Euler(0, 0, 0);
    public Vector3 rightScale     = Vector3.one;
}