using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;
using Meta.XR.MRUtilityKit;
using UnityEngine.AI;
using UnityEngine.UI;

public class SpaceMappingController : MonoBehaviour
{
    public static SpaceMappingController Instance { get; private set; }

    public AudioClip generateRoomSfx;
    public AudioClip deGenerateRoomSfx;
    public AudioClip generateTutorialroomSfx;
    
    public GameObject afterConnectBackGround;
    public GameObject beforeConnectBackGround;
    
    
    [Header("Scene Mesh")]
    private GameObject _sceneMeshObject;

    [Header("Cube Settings")]
    public float cubeSize = 0.2f;
    public Material cubeMaterial;

    [Header("Generation Settings")]
    public bool generateOnStart = true;

    public Image GenerateBar;
    
    
    
    private Vector2 roomGridSize;
    private Vector3 roomGridCenter;
    
    private List<GameObject> allCubes = new List<GameObject>(); // 생성된 모든 큐브 저장
    public GameObject loadingContext;
    public GameObject loadingCompleteContext;
    public Animator loadingCircleAnimator;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

    }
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

                allCubes.Add(cube); // 배열에 추가
                cube.SetActive(false);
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
                
                NavMeshObstacle obstacle = cube.AddComponent<NavMeshObstacle>();
                obstacle.carving = true;
                obstacle.carveOnlyStationary = false;
                obstacle.shape = NavMeshObstacleShape.Box;
                obstacle.center=new Vector3(0f, 2f, 0f);
                obstacle.size = new Vector3(0.2f, 0.2f, 0.2f);
                
                if (cubeMaterial != null)
                    cube.GetComponent<Renderer>().material = cubeMaterial;

                allCubes.Add(cube); // 배열에 추가
                cube.SetActive(false);
            }
        }
    }

    
    public void SwitchAllCubes(bool isOn)
    {
        // 기존에 진행중인 시퀀스가 있으면 정리
        DOTween.Kill("SwitchCubesSequence");

        Sequence seq = DOTween.Sequence();
        seq.SetId("SwitchCubesSequence");

        for (int i = 0; i < allCubes.Count; i++)
        {
            int index = i; // 클로저 문제 방지
            seq.AppendCallback(() =>
            {
                if (allCubes[index] != null)
                {
                    allCubes[index].SetActive(isOn);
                }
            });
            seq.AppendInterval(0.001f); // 각 큐브마다 0.1초 간격
        }
    }
    public void DestroyAllCubes()
    {
        foreach (var cube in allCubes)
        {
            if (cube != null) Destroy(cube);
        }

        allCubes.Clear();
    }

    public void MakeMRRoom()
    {
        StartCoroutine(RevealCubesWithTiming());
    }

    private IEnumerator RevealCubesWithTiming()
    {
        if (allCubes == null || allCubes.Count == 0)
            yield break;
        SoundManager.Instance.PlaySound(generateRoomSfx);
        List<GameObject> shuffledCubes = allCubes.OrderBy(_ => Random.value).ToList();
      
        float elapsed = 0f;
        float totalDuration = 10f;

        int index = 0;
        bool endDialogueShown = false;  // 추가: 한번만 실행되도록
        bool isStartContextShown = false;
        
        if (GenerateBar!= null)
            GenerateBar.fillAmount = 0f;
        
        while (index < shuffledCubes.Count && elapsed < totalDuration)
        {
            GameObject cube = shuffledCubes[index];
            if (cube != null)
                cube.SetActive(true);

            float delay;
            if (elapsed < 2f)
                delay = 0.1f;
            else if (elapsed < 5f)
                delay = 0.04f;
            else
                delay = 0.004f;

            yield return new WaitForSeconds(delay);
            elapsed += delay;
            index++;
            if (GenerateBar != null)
            {
                float progress = Mathf.Clamp01(elapsed / totalDuration);
                GenerateBar.fillAmount = progress;
            }
            
            if (elapsed >= 1f && !isStartContextShown)
            {
                isStartContextShown = true;
                loadingContext.SetActive(true);
                
            }
            
            // 8초 넘으면 아직 실행 안했으면 실행
            if (elapsed >= 9f && !endDialogueShown)
            {
                endDialogueShown = true;
               
                DialogueText.Instance.ShowDialogue(4);
                loadingContext.SetActive(false);
                loadingCompleteContext.SetActive(true);
                loadingCircleAnimator.speed = 0f;
            }
            
           
        }
        if (GenerateBar != null)
            GenerateBar.fillAmount = 1f;
        // 10초가 지나도 아직 비활성화된 큐브가 있다면 모두 활성화
        for (int i = index; i < shuffledCubes.Count; i++)
        {
            if (shuffledCubes[i] != null)
                shuffledCubes[i].SetActive(true);
        }
        SoundManager.Instance.StopSound();
        // 코루틴이 끝난 뒤 추가로 처리할게 있으면 여기 작성
        ControlCenter.Instance.DefualtUIOn(); // 컨트롤 패널 디폴트 UI로 변경
        SwitchBackGround(true);               // 인게임 배경으로 체인지
    }


    public void RemoveMRRoom()
    {
        SwitchBackGround(false);//다시 최초 배경으로 돌아옴
        DialogueText.Instance.ShowDialogue(5); // 데이터 접속을 종료합니다
        SoundManager.Instance.PlaySound(deGenerateRoomSfx);
        StartCoroutine(DestroyCubesWithTiming());
    }

    private IEnumerator DestroyCubesWithTiming()
    {
        if (allCubes == null || allCubes.Count == 0)
            yield break;

        List<GameObject> shuffledCubes = allCubes.OrderBy(_ => Random.value).ToList();

        float elapsed = 0f;
        float totalDuration = 10f;

        int index = 0;
        while (index < shuffledCubes.Count && elapsed < totalDuration)
        {
            GameObject cube = shuffledCubes[index];
            if (cube != null)
            {
                Destroy(cube);
            }

            float delay;
            if (elapsed < 2f)
                delay = 0.1f;
            else if (elapsed < 5f)
                delay = 0.04f;
            else
                delay = 0.004f;

            yield return new WaitForSeconds(delay);
            elapsed += delay;
            index++;
        }

        // 10초 지나도 남은 게 있다면 전부 삭제
        for (int i = index; i < shuffledCubes.Count; i++)
        {
            if (shuffledCubes[i] != null)
            {
                Destroy(shuffledCubes[i]);
            }
        }

        allCubes.Clear();

        SoundManager.Instance.StopSound(); 
        ControlCenter.Instance.SelectDataStart();
        
        
    }


    public void SwitchBackGround(bool isConnect)
    {
        if (isConnect)
        {
            afterConnectBackGround.SetActive(true);
            beforeConnectBackGround.SetActive(false);
        }
        else
        {
            afterConnectBackGround.SetActive(false);
            beforeConnectBackGround.SetActive(true);
        }
        
    }
    }



