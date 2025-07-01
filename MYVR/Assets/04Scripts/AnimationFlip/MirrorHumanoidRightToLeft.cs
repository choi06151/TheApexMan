using UnityEditor;
using UnityEngine;

public class MirrorHumanoidRightToLeft
{
    [MenuItem("Tools/✅ Mirror Humanoid Right to Left")]
    static void Mirror()
    {
        string path = "Assets/UD_infantry_08_attack_B_Right.anim"; // 여기에 경로 정확히 기입
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            Debug.LogError("❌ 애니메이션 클립을 찾을 수 없습니다.");
            return;
        }

        var bindings = AnimationUtility.GetCurveBindings(clip);
        int count = 0;

        foreach (var binding in bindings)
        {
            // 오른손 관련 muscle 이름 필터링
            if (!binding.propertyName.Contains("RightHand") &&
                !binding.propertyName.Contains("Right Arm") &&
                !binding.propertyName.Contains("Right Forearm") &&
                !binding.propertyName.Contains("Right Shoulder") &&
                !binding.propertyName.Contains("Right Index") &&
                !binding.propertyName.Contains("Right Middle") &&
                !binding.propertyName.Contains("Right Ring") &&
                !binding.propertyName.Contains("Right Little") &&
                !binding.propertyName.Contains("Right Thumb")) continue;

            var curve = AnimationUtility.GetEditorCurve(clip, binding);

            // 왼손용으로 이름 교체
            var newBinding = binding;
            newBinding.propertyName = binding.propertyName
                .Replace("Right", "Left");

            // 좌우 축 반전 필요 시 여기 추가 (현재는 복사만)
            AnimationUtility.SetEditorCurve(clip, newBinding, curve);
            count++;
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"✅ 오른손 → 왼손 커브 복사 완료: 총 {count}개");
    }
}
