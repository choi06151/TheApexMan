using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RigTest : MonoBehaviour
{
    public OVRSkeleton skeleton;

    void Start()
    {
        StartCoroutine(InspectBoneIds());
    }

    private IEnumerator InspectBoneIds()
    {
        while (skeleton.Bones.Count == 0)
        {
            yield return null;
        }

        var boneList = skeleton.Bones;
        Debug.Log($"[자동감지] 본 개수: {boneList.Count}");

        Debug.Log("------ [본 ID 목록] ------");
        foreach (var bone in boneList)
        {
            Debug.Log($"BoneId: {bone.Id} → Transform: {bone.Transform.name}");
        }

        Debug.Log("------ [추천 BoneId 종류] ------");
        var isXR = false;
        foreach (var bone in boneList)
        {
            if (bone.Id.ToString().Contains("XRHand"))
            {
                isXR = true;
                break;
            }
        }

        if (isXR)
        {
            Debug.Log("▶ XR 기반 손으로 감지됨 → BoneId는 'XRHand_ThumbProximal' 등 XR 계열을 사용하세요.");
        }
        else
        {
            Debug.Log("▶ 일반 OVR 기반 손으로 감지됨 → BoneId는 'Hand_Thumb1' 등 Hand 계열을 사용하세요.");
        }
    }
}