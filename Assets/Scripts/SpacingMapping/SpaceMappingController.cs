using System.Collections.Generic;
using UnityEngine;

public class SpaceMappingController : MonoBehaviour
{
    [Header("Scene Mesh")]
    private GameObject _sceneMeshObject;

    [Header("Cube Settings")]
    public float cubeSize = 0.2f;
    public Material cubeMaterial;

    [Header("Generation Settings")]
    public bool generateOnStart = true;

    private void Start()
    {
        if (generateOnStart)
        {
            GenerateFromTaggedSceneMesh();
        }
    }

    public void GenerateCubesFromMesh()
    {
        DialogueText.Instance.ShowDialogue("Welcome Master, I'm Waiting..");
        if (_sceneMeshObject == null)
        {
            Debug.LogError("Scene mesh object is not assigned.");
            return;
        }

        MeshFilter meshFilter = _sceneMeshObject.GetComponent<MeshFilter>();
        if (meshFilter == null || meshFilter.sharedMesh == null)
        {
            Debug.LogError("Scene mesh does not have a valid MeshFilter.");
            return;
        }

        Mesh mesh = meshFilter.sharedMesh;
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        Transform parent = new GameObject("GeneratedCubes").transform;
        parent.SetParent(transform);
        parent.localPosition = Vector3.zero;

        HashSet<Vector3> createdPositions = new HashSet<Vector3>();

        Vector3 min = Vector3.positiveInfinity;
        Vector3 max = Vector3.negativeInfinity;

        // 1차 생성
        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v1 = _sceneMeshObject.transform.TransformPoint(vertices[triangles[i]]);
            Vector3 v2 = _sceneMeshObject.transform.TransformPoint(vertices[triangles[i + 1]]);
            Vector3 v3 = _sceneMeshObject.transform.TransformPoint(vertices[triangles[i + 2]]);

            Vector3 center = (v1 + v2 + v3) / 3f;
            Vector3 quantized = Quantize(center);

            if (createdPositions.Contains(quantized))
                continue;

            createdPositions.Add(quantized);
            CreateCube(quantized, parent);

            min = Vector3.Min(min, quantized);
            max = Vector3.Max(max, quantized);
        }

        // 2차 보정 (빈 공간 채우기)
        for (float x = min.x; x <= max.x; x += cubeSize)
        {
            for (float y = min.y; y <= max.y; y += cubeSize)
            {
                for (float z = min.z; z <= max.z; z += cubeSize)
                {
                    Vector3 pos = new Vector3(x, y, z);
                    if (!createdPositions.Contains(pos))
                    {
                        // 주변에 큐브가 일정 개수 이상 있으면 보충
                        int neighborCount = CountNeighbors(pos, createdPositions);
                        if (neighborCount >= 2) // 기준은 상황에 따라 조절
                        {
                            createdPositions.Add(pos);
                            CreateCube(pos, parent);
                        }
                    }
                }
            }
        }

        Debug.Log($"Total Cubes Created: {createdPositions.Count}");
    }

    private Vector3 Quantize(Vector3 v)
    {
        return new Vector3(
            Mathf.Round(v.x / cubeSize) * cubeSize,
            Mathf.Round(v.y / cubeSize) * cubeSize,
            Mathf.Round(v.z / cubeSize) * cubeSize
        );
    }

    private void CreateCube(Vector3 position, Transform parent)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.SetParent(parent);
        cube.transform.position = position;
        cube.transform.localScale = Vector3.one * cubeSize;
        cube.tag = "SceneCube"; 
        if (cubeMaterial != null)
            cube.GetComponent<Renderer>().material = cubeMaterial;
    }

    private int CountNeighbors(Vector3 center, HashSet<Vector3> positions)
    {
        int count = 0;
        Vector3[] directions = {
            Vector3.right, Vector3.left,
            Vector3.up, Vector3.down,
            Vector3.forward, Vector3.back
        };

        foreach (var dir in directions)
        {
            Vector3 neighbor = center + dir * cubeSize;
            if (positions.Contains(neighbor))
                count++;
        }

        return count;
    }

    public void GenerateFromTaggedSceneMesh()
    {
        _sceneMeshObject = GameObject.FindWithTag("SceneMesh");

        if (_sceneMeshObject == null)
        {
            Debug.LogError("SceneMesh 태그가 붙은 오브젝트를 찾을 수 없습니다.");
            return;
        }

        GenerateCubesFromMesh();
    }
}
