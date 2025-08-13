using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OVRHandBoneFollower : MonoBehaviour
{
    public OVRSkeleton skeleton;

    [System.Serializable]
    public struct BoneMapping
    {
        public OVRSkeleton.BoneId boneId;   // Meta SDK의 본
        public Transform targetBone;        // 내 VR 애셋 본
        public Vector3 eulerOffset;         // 축 보정용 오프셋 회전 (예: (0, 0, -90))
    }

    public List<BoneMapping> boneMappings = new List<BoneMapping>();

    private Dictionary<OVRSkeleton.BoneId, Transform> skeletonBoneMap;

    IEnumerator Start()
    {
        // OVRSkeleton 초기화 기다리기
        while (skeleton.Bones.Count == 0)
        {
            yield return null;
        }

        // OVR 본 매핑
        skeletonBoneMap = new Dictionary<OVRSkeleton.BoneId, Transform>();
        foreach (var bone in skeleton.Bones)
        {
            skeletonBoneMap[bone.Id] = bone.Transform;
        }
    }

    void Update()
    {
        if (skeletonBoneMap == null) return;

        foreach (var mapping in boneMappings)
        {
            if (skeletonBoneMap.TryGetValue(mapping.boneId, out var src))
            {
                mapping.targetBone.position = src.position;

                // 오프셋 회전 적용
                Quaternion offset = Quaternion.Euler(mapping.eulerOffset);
                mapping.targetBone.rotation = src.rotation * offset;
            }
        }
    }
}