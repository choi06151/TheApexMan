using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EvolutionChip : MonoBehaviour
{
   
    
    [Header("따라갈 부모 오브젝트")]
    public GameObject parentObject;
    
    
    [Header("속도 및 거리 설정")] 
    public float followSpeed = 20f;
    public float distanceThreshold = 0.03f; // 손가락 간 거리 기준
    public ChipAppeareance chipAppeareance;
    private HashSet<Transform> fingerSet = new HashSet<Transform>();
    private Vector3 followOffset = Vector3.zero;
    private Vector3 originalPosition;
    private bool shouldFollow = false;
    private bool previousShouldFollow = false;
    public GameObject electVFx;
    private Coroutine vfxCoroutine;

    void Start()
    {
        originalPosition = parentObject.transform.position;
    }

    void Update()
    {
        List<Transform> closeFingers = GetCloseFingerGroup(fingerSet);
        shouldFollow = closeFingers.Count >= 2;

        if (shouldFollow != previousShouldFollow)
        {
            if (shouldFollow)
                OnFollowStart(closeFingers);
            else
                OnFollowEnd();
        }

        if (shouldFollow)
        {
            Vector3 center = GetCenterOfFingers(closeFingers);
            Vector3 targetPosition = center + followOffset;
            parentObject.transform.position = Vector3.Lerp(parentObject.transform.position, targetPosition, Time.deltaTime * followSpeed);
        }
        else
        {
            parentObject.transform.position = Vector3.Lerp(parentObject.transform.position, originalPosition, Time.deltaTime * followSpeed);
        }

        previousShouldFollow = shouldFollow;
    }

    void OnFollowStart(List<Transform> closeFingers)
    {
        Vector3 center = GetCenterOfFingers(closeFingers);
        followOffset = parentObject.transform.position - center;

        chipAppeareance.ChangeToGrabedMode();

        // electVFx 자연스럽게 키우기
        if (electVFx != null)
        {
            if (vfxCoroutine != null) StopCoroutine(vfxCoroutine);
            vfxCoroutine = StartCoroutine(ScaleVfxOverTime(Vector3.one * 0.01f, 0.1f));
        }
    }


    void OnFollowEnd()
    {
        if (chipAppeareance != null)
            chipAppeareance.ChangeToUIMode();

        // electVFx 자연스럽게 줄이기
        if (electVFx != null)
        {
            if (vfxCoroutine != null) StopCoroutine(vfxCoroutine);
            vfxCoroutine = StartCoroutine(ScaleVfxOverTime(Vector3.zero, 0.1f));
        }
    }


    List<Transform> GetCloseFingerGroup(IEnumerable<Transform> allFingers)
    {
        List<Transform> closeGroup = new List<Transform>();
        List<Transform> fingerList = new List<Transform>(allFingers);

        for (int i = 0; i < fingerList.Count; i++)
        {
            for (int j = i + 1; j < fingerList.Count; j++)
            {
                float dist = Vector3.Distance(fingerList[i].position, fingerList[j].position);
                if (dist <= distanceThreshold)
                {
                    if (!closeGroup.Contains(fingerList[i]))
                        closeGroup.Add(fingerList[i]);
                    if (!closeGroup.Contains(fingerList[j]))
                        closeGroup.Add(fingerList[j]);
                }
            }
        }

        return closeGroup;
    }

    Vector3 GetCenterOfFingers(List<Transform> fingers)
    {
        if (fingers.Count == 0) return Vector3.zero;

        Vector3 center = Vector3.zero;
        foreach (Transform finger in fingers)
            center += finger.position;

        return center / fingers.Count;
    }

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("PlayerFinger")&&!shouldFollow)
        {
            fingerSet.Add(other.transform);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PlayerFinger"))
        {
            fingerSet.Remove(other.transform);
        }
        
        if (other.CompareTag("PlayerWatch"))
        {
            chipAppeareance.ReturnBackOriginPosition();
            if (shouldFollow)
            {
                chipAppeareance.ChangeToGrabedMode();
            }
            else
            {
                chipAppeareance.ChangeToUIMode();
            }
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerWatch")&&shouldFollow)//현재 잡혀 있는데 흡수 사정거리에 들어오면 
        {
            chipAppeareance.ChangeToAbsorbMode(other.gameObject);
        }
    }


    IEnumerator ScaleVfxOverTime(Vector3 targetScale, float duration)
    {
        if (electVFx == null) yield break;

        Vector3 initialScale = electVFx.transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            electVFx.transform.localScale = Vector3.Lerp(initialScale, targetScale, t);
            yield return null;
        }

        electVFx.transform.localScale = targetScale; // 보정
    }
}
