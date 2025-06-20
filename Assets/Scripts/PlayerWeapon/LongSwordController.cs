using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LongSwordController : MonoBehaviour
{
    private Transform _leftHand;
    private Transform _rightHand;

    private Transform _mainHand;
    private Transform _subHand;
    private bool _isActive;

    private Vector3 _positionOffset;
    [SerializeField] private Vector3 rotationEulerOffset; // 인스펙터에서 조정

    void Update()
    {
        if (!_isActive) return;

        Vector3 mainPos = _mainHand.position;
        Vector3 subPos = _subHand.position;

        // forward: 보조손 → 주손 방향
        Vector3 forward = (mainPos - subPos).normalized;

        // 💡 손 위치 평면 기준으로 right 계산 (World Up 기준이 아님!)
        Vector3 handDir = mainPos - subPos;
        Vector3 camForward = Camera.main.transform.forward;

        // ✨ forward 기준으로 수직인 평면 벡터(up)를 생성
        Vector3 right = Vector3.Cross(camForward, forward).normalized;
        Vector3 up = Vector3.Cross(forward, right);

        Quaternion rot = Quaternion.LookRotation(forward, up);

        Vector3 midpoint = (mainPos + subPos) * 0.5f;
        transform.position = midpoint + _positionOffset;
        transform.rotation = rot * Quaternion.Euler(rotationEulerOffset);
    }


    public void Activate(bool isLeftHand, Vector3 posoffset, Quaternion unusedRotOffset, Vector3 scale)
    {
        RigTest.instance.callDebug("isActive");

        _leftHand = WeaponControl.instance.leftLongWordSlot.transform;
        _rightHand = WeaponControl.instance.rightLongWordSlot.transform;

        _mainHand = isLeftHand ? _leftHand : _rightHand;
        _subHand = isLeftHand ? _rightHand : _leftHand;

        _positionOffset = posoffset;
        transform.localScale = scale;
        _isActive = true;
    }
}

