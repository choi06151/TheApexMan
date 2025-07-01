using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class MirrorRightToLeft : MonoBehaviour
{
    [MenuItem("Tools/Mirror to LeftHand Only (Remove RightHand)")]
    static void MirrorToLeftHandOnly()
    {
        string originalPath = "Assets/UD_infantry_08_attack_B.anim";
        string newPath = "Assets/UD_infantry_08_attack_B_LeftOnly.anim";

        AnimationClip originalClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(originalPath);
        if (originalClip == null)
        {
            Debug.LogError("애니메이션 클립을 찾을 수 없습니다.");
            return;
        }

        AnimationClip newClip = new AnimationClip();
        EditorUtility.CopySerialized(originalClip, newClip);
        AssetDatabase.CreateAsset(newClip, newPath);

        var bindings = AnimationUtility.GetCurveBindings(newClip);

        // 기존 RightHand 관련 curve 제거
        foreach (var binding in bindings)
        {
            if (binding.propertyName.Contains("Right"))
            {
                AnimationUtility.SetEditorCurve(newClip, binding, null); // 삭제
            }
        }

        // 다시 bindings 가져오기 (Right 제거된 상태)
        bindings = AnimationUtility.GetCurveBindings(newClip);
        var newCurves = new List<(EditorCurveBinding, AnimationCurve)>();

        foreach (var binding in bindings)
        {
            if (!binding.propertyName.Contains("Right")) continue;

            AnimationCurve curve = AnimationUtility.GetEditorCurve(newClip, binding);
            EditorCurveBinding newBinding = binding;
            newBinding.propertyName = binding.propertyName.Replace("Right", "Left");

            // z축 회전 반전
            if (newBinding.propertyName.Contains(".z"))
            {
                AnimationCurve invertedCurve = new AnimationCurve();
                foreach (var key in curve.keys)
                    invertedCurve.AddKey(key.time, -key.value);
                newCurves.Add((newBinding, invertedCurve));
            }
            else
            {
                newCurves.Add((newBinding, curve));
            }
        }

        foreach (var (binding, curve) in newCurves)
        {
            AnimationUtility.SetEditorCurve(newClip, binding, curve);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("✅ 오른손 삭제, 왼손 전용 애니메이션 생성 완료: " + newPath);
    }
}
