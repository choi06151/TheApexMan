using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Meta.XR.MRUtilityKit;
using UnityEngine;

public class ArmoryScript : MonoBehaviour
{
    public static ArmoryScript instance { get; private set; }
    
    
    [Header("롱소드 계열")]
    public List<WeaponData> longSwords;      

    [Header("숏소드 계열")]
    public List<WeaponData> shortSwords;

    [Header("투척물 계열")]
    public List<WeaponData> throwObjects;

    [SerializeField]
    private List<GameObject> allWeaponCreator;
    
    [SerializeField]
    private List<GameObject> CreatedObjects;

    public GameObject controlPanel;
    private float avoidDistance = 0.7f; 
    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }


        instance = this;
        
        DontDestroyOnLoad(gameObject);
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void MakeArmory()
{
    var room = MRUK.Instance.GetCurrentRoom();
    if (room == null)
    {
        Debug.LogError("MRUK Room 정보를 찾을 수 없습니다.");
        return;
    }

    List<Vector3> wallCenters = new List<Vector3>();
    foreach (var anchor in room.Anchors)
    {
        if ((anchor.Label & MRUKAnchor.SceneLabels.WALL_FACE) != 0)
        {
            wallCenters.Add(anchor.transform.position);
        }
    }

    if (wallCenters.Count < 4)
    {
        Debug.LogWarning("WALL_FACE 앵커가 4개 미만입니다.");
        return;
    }

    List<(Vector3 a, Vector3 b, float dist)> pairs = new();
    for (int i = 0; i < wallCenters.Count; i++)
    {
        for (int j = i + 1; j < wallCenters.Count; j++)
        {
            float d = Vector3.Distance(wallCenters[i], wallCenters[j]);
            pairs.Add((wallCenters[i], wallCenters[j], d));
        }
    }

    var sorted = pairs.OrderByDescending(p => p.dist).ToList();
    var pair1 = sorted[0];
    var pair2 = sorted[1];

    Vector3 center = (pair1.a + pair1.b + pair2.a + pair2.b) / 4f;
    Vector3 dirX = (pair1.b - pair1.a).normalized;
    float halfX = Vector3.Distance(pair1.a, pair1.b) / 2f;

    Vector3 dirZ = Vector3.Cross(Vector3.up, dirX).normalized;
    float halfZ = Vector3.Distance(pair2.a, pair2.b) / 2f;

// ---------------------------
// 사이즈만 축소
    float shrinkRate = 0.8f; // 80%로 줄임
    halfX *= shrinkRate;
    halfZ *= shrinkRate;
// ---------------------------

    Vector3 corner1 = center - dirX * halfX - dirZ * halfZ;
    Vector3 corner2 = center + dirX * halfX - dirZ * halfZ;
    Vector3 corner3 = center + dirX * halfX + dirZ * halfZ;
    Vector3 corner4 = center - dirX * halfX + dirZ * halfZ;


    // 총 경로 길이
    float totalLength = 
        Vector3.Distance(corner1, corner2) +
        Vector3.Distance(corner2, corner3) +
        Vector3.Distance(corner3, corner4) +
        Vector3.Distance(corner4, corner1);

    // 무기 개수에 맞게 간격
    int weaponCount = allWeaponCreator.Count;
    //float interval = totalLength / weaponCount;
    float interval = 1;
    // 무기 순서를 위한 index
    int weaponIndex = 0;

    // 네 변 돌면서 배치
    weaponIndex = CreateWeaponLine(corner1, corner2, interval, weaponIndex);
    weaponIndex = CreateWeaponLine(corner2, corner3, interval, weaponIndex);
    weaponIndex = CreateWeaponLine(corner3, corner4, interval, weaponIndex);
    weaponIndex = CreateWeaponLine(corner4, corner1, interval, weaponIndex);
}




  
    private int CreateWeaponLine(Vector3 start, Vector3 end, float interval, int weaponIndex)
    {
        Vector3 dir = (end - start).normalized;
        float totalDist = Vector3.Distance(start, end);
        int count = Mathf.FloorToInt(totalDist / interval);

        float cameraY = Camera.main.transform.position.y;

        for (int i = 0; i < count; i++)
        {
            if (weaponIndex >= allWeaponCreator.Count)
                break;

            Vector3 spawnPos = start + dir * (i * interval);
            spawnPos.y = cameraY;

            // 컨트롤패널 근처라면 설치 안하고 같은 무기를 다음 위치에서 다시 시도
            if (controlPanel != null && Vector3.Distance(spawnPos, controlPanel.transform.position) < avoidDistance)
            {
                continue; // index++ 안함, 같은 무기를 다음 위치에서 시도
            }

            var prefab = allWeaponCreator[weaponIndex];
            GameObject createdThing = Instantiate(prefab, spawnPos, Quaternion.LookRotation(-dir));
            CreatedObjects.Add(createdThing);

            weaponIndex++; // 무기 설치하고 나서 index++ 
        }

        return weaponIndex;
    }




    public void CloseArmory()
    {
        foreach (var temp in CreatedObjects)
        {
            Destroy(temp);
        }
    }


    public void StartWeapon()
    {
        PlayerStatus status=PlayerStatus.instance;
        status.EquipNewWeapon(true, shortSwords[0].type, ArmoryScript.instance.shortSwords[0]);
        status.EquipNewWeapon(true, throwObjects[0].type, ArmoryScript.instance.throwObjects[0]);
        status.EquipNewWeapon(false, shortSwords[0].type, ArmoryScript.instance.shortSwords[0]);
        status.EquipNewWeapon(false, throwObjects[0].type, ArmoryScript.instance.throwObjects[0]);
        status.EquipNewWeapon(false, longSwords[0].type, ArmoryScript.instance.longSwords[0]);
        status.EquipNewWeapon(true, longSwords[0].type, ArmoryScript.instance.longSwords[0]);
        
        GameManager.instance.playerData.GetNewWeapon(shortSwords[0]);
        GameManager.instance.playerData.GetNewWeapon(longSwords[0]);
        GameManager.instance.playerData.GetNewWeapon(throwObjects[0]);
        
        
        GameManager.instance.playerData.GetNewWeapon(shortSwords[1]);
        GameManager.instance.playerData.GetNewWeapon(longSwords[1]);
        GameManager.instance.playerData.GetNewWeapon(shortSwords[2]);
        GameManager.instance.playerData.GetNewWeapon(longSwords[2]);
    }
    

}