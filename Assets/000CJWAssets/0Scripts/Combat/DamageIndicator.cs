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

        // 플레이어(카메라) 위치 가져오기
        Vector3 playerPosition = Camera.main.transform.position;

        // 거리 계산
        float distance = Vector3.Distance(transform.position, playerPosition);

        // 거리에 따라 scale 계산
        float scale = Mathf.Lerp(0.5f, 6f, distance / 15f);
        scale = Mathf.Clamp(scale, 0.5f, 6f);

        // 스케일 키우기
        transform.DOScale(scale, 2f);

        // XZ 살짝 랜덤
        float randomX = Random.Range(-0.1f, 0.1f);
        float randomZ = Random.Range(-0.1f, 0.1f);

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