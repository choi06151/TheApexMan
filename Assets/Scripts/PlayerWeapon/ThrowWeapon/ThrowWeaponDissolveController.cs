using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ThrowWeaponDissolveController : MonoBehaviour
{
    private Material _material;
    private static readonly int DissolveID = Shader.PropertyToID("_Dissolve");

    void Start()
    {
        // Renderer에서 material을 복사해서 사용 (Instance 생성)
        Renderer ren = GetComponent<Renderer>();
        if (ren == null)
            ren = GetComponentInChildren<Renderer>();
        
        if (ren != null)
            _material = ren.material;
    }

    public void Dissolve(bool isOn)
    {
        if (_material == null) return;

        // 현재 실행 중인 Tween을 중지
        DOTween.Kill(_material);

        // 목표값 설정 (isOn == true → 1, false → 0)
        float targetValue = isOn ? 0f : 1f;

        // 0.2초 동안 Tween
        DOTween.To(
            () => _material.GetFloat(DissolveID),          // 시작값 Getter
            x => _material.SetFloat(DissolveID, x),        // 변경 Setter
            targetValue,                                   // 목표 값
            0.2f                                          // duration
        ).SetTarget(_material);                            // 이 Material을 Target으로 설정해서 Kill시 구분 가능
    }
}