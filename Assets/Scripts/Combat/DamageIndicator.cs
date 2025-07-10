using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class DamageIndicator : MonoBehaviour
{
    private Transform camTransform;
    public TextMeshPro text;
    void Start()
    {
        camTransform = Camera.main.transform;
       
    }

    void Update()
    {
        // 항상 카메라 바라보기
        transform.LookAt(transform.position + camTransform.rotation * Vector3.forward,
            camTransform.rotation * Vector3.up);
    }


    public void InitSet(int damage) 
    {
        text.text = damage.ToString();

        // 처음 scale 0
        transform.localScale = Vector3.zero;

        // 스케일 키우기
        transform.DOScale(0.5f, 2f);

        // XZ 살짝 랜덤
        float randomX = Random.Range(-0.03f, 0.03f);
        float randomZ = Random.Range(-0.03f, 0.03f);

        Vector3 targetPos = new Vector3(
            transform.position.x + randomX,
            transform.position.y + 0.15f,
            transform.position.z + randomZ
        );

        // 이동
        transform.DOMove(targetPos, 2f);

        // FadeOut
        text.DOFade(0, 0.3f).SetDelay(3f);

        // 제거
        Destroy(this.gameObject, 3.3f);
    }

}