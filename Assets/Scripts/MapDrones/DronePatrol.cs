using UnityEngine;
using DG.Tweening;

public class DronePatrolDOTween : MonoBehaviour
{
    private Vector3 range = new Vector3(50f, 2f, 50f); // 이동 범위
    private float moveSpeed = 3f;                      // 이동 속도
    private float waitTime = 2f;                       // 도달 후 대기 시간

    private Vector3 originPoint;

    private void Start()
    {
        originPoint = transform.position; // 시작 위치를 현재 위치로 설정
        MoveToRandomPoint();
    }

    void MoveToRandomPoint()
    {
        Vector3 randomOffset = new Vector3(
            Random.Range(-range.x, range.x),
            Random.Range(-range.y, range.y),
            Random.Range(-range.z, range.z)
        );

        Vector3 targetPos = originPoint + randomOffset;
        float distance = Vector3.Distance(transform.position, targetPos);
        float duration = distance / moveSpeed;

        transform.DOMove(targetPos, duration)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                DOVirtual.DelayedCall(waitTime, () =>
                {
                    MoveToRandomPoint();
                });
            });
    }
}