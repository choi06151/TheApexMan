using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckHandToChip : MonoBehaviour
{
    public ChipAppeareance chipAppeareance;
    public ChipApply chipApply;
    public GameObject targetObject; // Alpha 조절 대상 (ex. touchRange)

    private List<Transform> fingersInRange = new List<Transform>();
    private Renderer targetRenderer;
    private Material targetMaterial;
 
    
    [Header("투명도 조절")]
    public float maxAlpha = 0.4f;
    public float maxDistance = 0.2f; // 이 거리 이내면 alpha = maxAlpha, 더 멀면 alpha ↓

    
    
    private void Start()
    {
        if (targetObject != null)
        {
            targetRenderer = targetObject.GetComponent<Renderer>();
            if (targetRenderer != null)
            {
                targetMaterial = targetRenderer.material;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerFinger"))
        {
            if (!fingersInRange.Contains(other.transform))
                fingersInRange.Add(other.transform);

            if (fingersInRange.Count == 1)
            {
                chipAppeareance.ChangeToUIMode();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PlayerFinger"))
        {
            if (fingersInRange.Contains(other.transform))
                fingersInRange.Remove(other.transform);

            if (fingersInRange.Count == 0)
            {
                chipAppeareance.ChangeToDefaultMode();
            }
        }
    }

   
    private void Update()
    {
        if (targetMaterial == null || fingersInRange.Count == 0)
            return;

        float minDistance = float.MaxValue;
        Vector3 targetPos = targetObject.transform.position;

        foreach (Transform finger in fingersInRange)
        {
            float dist = Vector3.Distance(finger.position, targetPos);
            if (dist < minDistance)
                minDistance = dist;
        }

        // 거리 기반 알파 계산 (거리가 가까울수록 알파 큼)
        float t = Mathf.Clamp01(1f - (minDistance / maxDistance));
        float alpha = t * maxAlpha;

        // 알파값 적용
        Color baseColor = targetMaterial.GetColor("_BaseColor");
        targetMaterial.SetColor("_BaseColor", new Color(baseColor.r, baseColor.g, baseColor.b, alpha));

        // 알파값에 따른 활성/비활성 처리
        if (alpha <= 0f)
        {
            targetRenderer.enabled=false;
            
        }
        else if (alpha >= 0.1f )
        {
            targetRenderer.enabled=true;
           
        }
    }

}
