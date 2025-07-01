using UnityEditor;
using UnityEngine;

public class Mirr
{
    [MenuItem("Tools/📄 Print Animation Curve Bindings")]
    static void PrintBindings()
    {
        string path = "Assets/UD_infantry_08_attack_B_Right.anim"; // 경로 수정 필요
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);

        if (clip == null)
        {
            Debug.LogError("❌ 애니메이션 클립을 찾을 수 없습니다.");
            return;
        }

        var bindings = AnimationUtility.GetCurveBindings(clip);

        Debug.Log($"▶ 총 {bindings.Length}개의 커브가 있습니다:");

        foreach (var binding in bindings)
        {
            Debug.Log($"path: {binding.path}, property: {binding.propertyName}");
        }
    }
}
