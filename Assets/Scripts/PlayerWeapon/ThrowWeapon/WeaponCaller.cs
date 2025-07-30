using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Oculus.Interaction;
using Tween = DG.Tweening.Tween;

public class WeaponCaller : MonoBehaviour
{
    [SerializeField] private GameObject _trailVfx;

    private Transform _homingLocation;
    [SerializeField] private float flyTime = 1.0f;     // 이동 시간
    [SerializeField] private float jumpPower = 2.0f;   // 포물선 높이
    [SerializeField] private Ease flyEase = Ease.Linear;

    [Header("Hover Settings")]
    [SerializeField] private float hoverDistance = 0.002f;
    [SerializeField] private float hoverTime = 4f;

    public float teleportDistance = 100f;

    private Tween hoverTween;
    private Grabbable _grabbable;

    private float checkDuration = 2f;
    private float elapsedTime = 0f;

    private WatchController.WatchType _weaponLocaiton;

    private void Awake()
    {
        _grabbable = GetComponent<Grabbable>();
    }

    public void CallWeapon(WatchController.WatchType location)
    {
        // 가까우면 소환 안 함
        if (!CheckDistanceToTarget(location))
            return;

        // 무기를 카메라 앞으로 순간이동
        TeleportInFrontOfCamera();

        _weaponLocaiton = location;
        _homingLocation = (location == WatchController.WatchType.LeftWatch)
            ? WeaponControl.instance.leftHand.transform
            : WeaponControl.instance.rightHand.transform;

        MovingStart();

        bool slowTriggered = false;

        // DOJump로 포물선 이동
        Tween jumpTween = null;
        jumpTween = transform
            .DOJump(_homingLocation.position, jumpPower, 1, flyTime)
            .SetEase(flyEase)
            .OnUpdate(() =>
            {
                float elapsed = jumpTween.Elapsed();       // 트윈 진행 시간
                float remainingTime = flyTime - elapsed;   // 남은 시간

                // 도착 1초 전 슬로우 모션 시작
                if (!slowTriggered && remainingTime <= 0.2f)
                {
                    slowTriggered = true;
                    OnSlow(true); // 슬로우 모션 발동
                }
            })
            .OnComplete(() =>
            {
                // 도착 후 Hover 시작
                StartHover();
            });
    }

    /// <summary>
    /// 도착 1초 전 슬로우 모션 (복귀는 외부에서 처리)
    /// </summary>
    private void OnSlow(bool isOn)
    {
        if (isOn)
        {
            Debug.Log("슬로우 모션 시작!");
            // 여기서는 시작만, 복귀는 사용자가 구현
            Time.timeScale = 0.2f;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
        }
    }

    private void StartHover()
    {
        MovingComplete();
        
        Vector3 startPos = transform.position;

        // 기존 트윈 제거
        hoverTween?.Kill();
        elapsedTime = 0f;

        // Hover 트윈 + Grab 감지
        hoverTween = transform.DOMoveY(startPos.y + hoverDistance, hoverTime / 2f)
            .SetLoops(2, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .OnUpdate(() =>
            {
                elapsedTime += Time.deltaTime;

                bool isGrabbed = _grabbable.IsGrabbed;
                
                if (isGrabbed)
                {
                    Debug.Log("무기 Grab됨! 트윈 종료");
                    DialogueText.Instance.PrintDebug("drag");
                    IsGrabed();
                }
                else if (elapsedTime >= checkDuration)
                {
                    // 2초 지나도 Grab 안되면 중단
                    hoverTween.onUpdate = null;
                    DontGrab();
                }
            });
    }

    private bool CheckDistanceToTarget(WatchController.WatchType location)
    {
        float minDistance = 0.3f;

        if (location == WatchController.WatchType.LeftWatch)
        {
            float distance = Vector3.Distance(transform.position, WeaponControl.instance.leftHand.transform.position);
            if (distance < minDistance) return false;
        }
        else
        {
            float distance = Vector3.Distance(transform.position, WeaponControl.instance.rightHand.transform.position);
            if (distance < minDistance) return false;
        }

        return true;
    }

    public void IsGrabed()
    {
        PlayerStatus.instance.SwitchHandOutline(_weaponLocaiton, false);
        GetComponent<Outline>().enabled = false;
        transform.DOKill();
        hoverTween = null;
    }

    private void MovingStart()
    {
        PlayerStatus.instance.SwitchHandOutline(_weaponLocaiton, true);
        GetComponent<Outline>().enabled = true;
        GetComponent<ThrowWeaponDissolveController>().Dissolve(true);
        //_trailVfx.SetActive(true);
    }

    private void MovingComplete()
    {
        //_trailVfx.SetActive(false);
    }

    private void DontGrab()
    {
        PlayerStatus.instance.SwitchHandOutline(_weaponLocaiton, false);
        GetComponent<Outline>().enabled = false;
        
        // 60초 후 Dissolve(false)
        DOVirtual.DelayedCall(60f, () =>
        {
            GetComponent<ThrowWeaponDissolveController>().Dissolve(false);
        });
    }

    public void TeleportInFrontOfCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 targetPos = cam.transform.position + cam.transform.forward * teleportDistance;
        transform.position = targetPos;
    }
}
