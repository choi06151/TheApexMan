using UnityEditor;
using UnityEngine;

public class FixLegsInAnim
{
    [MenuItem("Tools/Fix Legs in Animation")]
    static void FixLegs()
    {
        string path = "Assets/PullRifle.anim"; // 경로 수정 필요
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            Debug.LogError("애니메이션 파일이 없습니다.");
            return;
        }

        float offset = 0.05f;

        string[] legPaths = { "LeftUpperLeg", "RightUpperLeg" };

        foreach (string leg in legPaths)
        {
            EditorCurveBinding binding = new EditorCurveBinding
            {
                path = leg,
                type = typeof(Transform),
                propertyName = "m_LocalPosition.x"
            };

            AnimationCurve curve = AnimationUtility.GetEditorCurve(clip, binding);
            if (curve == null) continue;

            for (int i = 0; i < curve.keys.Length; i++)
            {
                Keyframe key = curve.keys[i];
                key.value += leg.Contains("Left") ? -offset : offset;
                curve.MoveKey(i, key);
            }

            AnimationUtility.SetEditorCurve(clip, binding, curve);
        }

        Debug.Log("✅ 다리 위치 수정 완료!");
    }
}

