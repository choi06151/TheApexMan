using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChipDisplay : MonoBehaviour
{
    private Transform cameraTransform;

    void Start()
    {
        // 메인 카메라의 Transform 가져오기
        cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // 카메라 방향을 바라보도록 설정
        transform.LookAt(cameraTransform);

        // 위쪽 방향을 유지하고 싶다면 아래와 같이 변경 가능
        // transform.rotation = Quaternion.LookRotation(cameraTransform.position - transform.position, Vector3.up);
    }
}