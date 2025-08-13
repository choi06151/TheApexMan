using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;  // DOTween 네임스페이스 추가

public class SwordEffectController : MonoBehaviour
{
    [SerializeField]
    List<GameObject> swordEffects = new List<GameObject>();

    void Start()
    {
        SetEffectScale(0);
    }

    public void SetEffectScale(float inputScale)
    {
        foreach (var effect in swordEffects)
        {
            if (inputScale == 0)
            {
                // 현재 크기에서 (0,0,0)으로 0.5초 동안 부드럽게 줄어들기
                effect.transform.DOScale(Vector3.zero, 0.5f);
            }
            else
            {
                // 즉시 원하는 크기로 설정
                effect.transform.localScale = new Vector3(inputScale, inputScale, inputScale);
            }
        }
    }
}