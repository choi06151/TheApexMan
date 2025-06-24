using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Meta.XR.MRUtilityKit;

public class SpaceMappingController : MonoBehaviour
{
    [Header("Scene Mesh")]
    private GameObject _sceneMeshObject;

    [Header("Cube Settings")]
    public float cubeSize = 0.2f;
    public Material cubeMaterial;

    [Header("Generation Settings")]
    public bool generateOnStart = true;

    private Vector2 roomGridSize;
    private Vector3 roomGridCenter;
    [Header("Bounding Cube")]
    public GameObject boundingCube;
    private Transform _boundingCubeTransform;
    public Material boundingCubeMaterial;
    
    private void Start()
    {
        if (generateOnStart)
        {
            GenerateFromTaggedSceneMesh();
        }
    }

    public void GenerateFromTaggedSceneMesh()
    {
        _sceneMeshObject = GameObject.FindWithTag("SceneMesh");

        if (_sceneMeshObject == null)
        {
            Debug.LogError("SceneMesh 태그가 붙은 오브젝트를 찾을 수 없습니다.");
            return;
        }

        GenerateRoomCubes();
    }

    public void GenerateRoomCubes()
    {
        var room = MRUK.Instance.GetCurrentRoom();
        if (room == null)
        {
            Debug.LogError("MRUK Room 정보를 찾을 수 없습니다.");
            return;
        }

        Vector3? floorPos = null;
        Vector3? ceilingPos = null;
        List<Vector3> wallCenters = new List<Vector3>();

        foreach (var anchor in room.Anchors)
        {
            if ((anchor.Label & MRUKAnchor.SceneLabels.FLOOR) != 0)
                floorPos = anchor.transform.position;
            else if ((anchor.Label & MRUKAnchor.SceneLabels.CEILING) != 0)
                ceilingPos = anchor.transform.position;
            else if ((anchor.Label & MRUKAnchor.SceneLabels.WALL_FACE) != 0)
                wallCenters.Add(anchor.transform.position);
        }

        if (floorPos == null || ceilingPos == null || wallCenters.Count < 4)
        {
            Debug.LogWarning("FLOOR, CEILING 또는 WALL_FACE 앵커가 부족합니다.");
            return;
        }

        float floorY = floorPos.Value.y;
        float ceilingY = ceilingPos.Value.y;
        float height = Mathf.Abs(ceilingY - floorY);

        Transform parent = new GameObject("RoomCubeGrid").transform;
        parent.SetParent(transform);

        roomGridCenter = wallCenters.Aggregate(Vector3.zero, (acc, v) => acc + v) / wallCenters.Count;
        float maxX = wallCenters.Max(p => Mathf.Abs(p.x - roomGridCenter.x));
        float maxZ = wallCenters.Max(p => Mathf.Abs(p.z - roomGridCenter.z));
        roomGridSize = new Vector2(maxX * 2f, maxZ * 2f);
        roomGridSize *= 1.2f;
        CreateFlatGridPlane(roomGridCenter, roomGridSize, floorY, parent, isCeiling: false);
        CreateFlatGridPlane(roomGridCenter, roomGridSize, ceilingY, parent, isCeiling: true);

        if (wallCenters.Count != 4)
        {
            Debug.LogError("벽 포인트는 정확히 4개여야 합니다.");
            return;
        }

        // 거리 기반으로 마주보는 두 쌍 구하기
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
        var pair1 = sorted[0]; // 가장 긴 쌍
        var pair2 = sorted[1]; // 두 번째 긴 쌍

        Transform wallParent = new GameObject("WallCubes").transform;
        wallParent.SetParent(transform);

        CreateWallPair(pair1.a, pair1.b, pair1.dist, height, floorY, wallParent);
        CreateWallPair(pair2.a, pair2.b, pair2.dist, height, floorY, wallParent);
        
        

    }

    private void CreateFlatGridPlane(Vector3 center, Vector2 size, float y, Transform parent, bool isCeiling)
    {
        float step = cubeSize;
        Vector3 origin = new Vector3(center.x - size.x / 2f, y, center.z - size.y / 2f);

        for (float x = 0; x <= size.x; x += step)
        {
            for (float z = 0; z <= size.y; z += step)
            {
                Vector3 pos = origin + new Vector3(x, 0, z);
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.SetParent(parent);
                cube.transform.position = pos;
                cube.transform.localScale = Vector3.one * step;
                cube.tag = "SceneCube";

                if (cubeMaterial != null)
                    cube.GetComponent<Renderer>().material = cubeMaterial;
            }
        }
    }

    private void CreateWallPair(Vector3 a, Vector3 b, float length, float height, float floorY, Transform parent)
    {
        Vector3 mid = (a + b) / 2f;
        Vector3 dir = (b - a).normalized;
        Vector3 perp = Vector3.Cross(Vector3.up, dir).normalized;

        float halfLength = length / 2f;

        // 벽의 중심 기준으로 시작점 계산
        Vector3 wall1Start = mid + perp * halfLength - dir * halfLength;
        Vector3 wall2Start = mid - perp * halfLength - dir * halfLength;

        CreateWallStretch(wall1Start, dir, length, height, floorY, parent);
        CreateWallStretch(wall2Start, dir, length, height, floorY, parent);
    }

    private void CreateWallStretch(Vector3 startPos, Vector3 alongDir, float length, float height, float floorY, Transform parent)
    {
        int widthSteps = Mathf.CeilToInt(length / cubeSize);
        int heightSteps = Mathf.CeilToInt(height / cubeSize);

        for (int i = 0; i <= widthSteps; i++)
        {
            for (int j = 0; j <= heightSteps; j++)
            {
                Vector3 pos = startPos + alongDir * (i * cubeSize);
                pos.y = floorY + j * cubeSize;

                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.SetParent(parent);
                cube.transform.position = pos;
                cube.transform.localScale = Vector3.one * cubeSize;
                cube.tag = "SceneCube";

                if (cubeMaterial != null)
                    cube.GetComponent<Renderer>().material = cubeMaterial;
            }
        }
    }
    
    
        
      
    }



