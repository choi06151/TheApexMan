using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayWeapon : MonoBehaviour
{
    private float _floatAmplitude = 0.1f; // 떠오르는 높이
    private float _floatFrequency = 0.5f;    // 떠오르는 속도

    private Vector3 _startPos;

    void Start()
    {
        _startPos = transform.position;
    }

    void Update()
    {
        // sin 함수를 사용하여 부드러운 상하 움직임 생성
        float newY = Mathf.Sin(Time.time * _floatFrequency) * _floatAmplitude;
        transform.position = _startPos + new Vector3(0f, newY, 0f);
    }
}