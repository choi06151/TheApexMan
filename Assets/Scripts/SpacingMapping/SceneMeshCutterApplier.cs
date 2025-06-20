using System;
using UnityEngine;

public class SceneMeshCutterApplier : MonoBehaviour
{
    public Renderer sceneMeshRenderer;
    public float fadeSmoothness = 0.2f;
    private bool isOverlapping = false;
    private Bounds currentBounds;
    

    void Start()
    {
       
    }
    
    void OnTriggerStay(Collider other)
    {
        // 충돌 대상이 "SceneMesh"일 경우만
        if (other.CompareTag("SceneMesh"))
        {
            isOverlapping = true;
            currentBounds = GetComponent<Collider>().bounds;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("SceneMesh"))
        {
            isOverlapping = false;
        }
    }

    void Update()
    {
        void Update()
        {
            if (sceneMeshRenderer == null)
                return;

            Material mat = sceneMeshRenderer.material;

            if (isOverlapping)
            {
                mat.SetFloat("_CutterEnabled", 1f);
                mat.SetVector("_CutterCenter", currentBounds.center);
                mat.SetVector("_CutterSize", currentBounds.size);
                mat.SetFloat("_FadeSmooth", fadeSmoothness);
            }
            else
            {
                mat.SetFloat("_CutterEnabled", 0f);
            }
        }

    }

    public void TryGetSceneMesh()
    {
        // 태그가 "SceneMesh"인 오브젝트 찾아서 MeshRenderer 자동 연결
        GameObject sceneMeshObj = GameObject.FindWithTag("SceneMesh");
        if (sceneMeshObj != null)
        {
            sceneMeshRenderer = sceneMeshObj.GetComponent<Renderer>();
            Debug.Log("SceneMesh 연결 완료: " + sceneMeshRenderer.name);
        }
        else
        {
            Debug.LogWarning("SceneMesh 태그를 가진 오브젝트를 찾을 수 없습니다!");
        }
    }
    
}