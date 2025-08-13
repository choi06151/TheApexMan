using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TutorialHandler : MonoBehaviour
{
    public static TutorialHandler Instance { get; private set; }

    private Tween _weaponCheckTween;
    private Tween _pairingCheckTween;
    private Tween _traitAbsorbCheckTween;
    private Tween _traitUiCheckTween;

    private void Awake()
    {
        // 싱글턴 초기화
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// 무기 생성 체크 시작
    /// </summary>
    public void CheckWeaponCreated()
    {
        _weaponCheckTween?.Kill();
        
        
        _weaponCheckTween = DOVirtual.DelayedCall(0.5f, () =>
        {
            if (IsWeaponCreated())
            {
                Debug.Log("무기 생성 확인 완료!");
                _weaponCheckTween.Kill();
                OnWeaponCreated();
            }
        }).SetLoops(-1); // 무한 반복
    }

    /// <summary>
    /// 페어링 성공 체크 시작
    /// </summary>
    public void CheckParingSuccessed()
    {
        _pairingCheckTween?.Kill();
       
        _pairingCheckTween = DOVirtual.DelayedCall(0.5f, () =>
        {
            if (IsPairingSuccess())
            {
                Debug.Log("페어링 성공!");
                _pairingCheckTween.Kill();
                OnPairingSuccess();
            }
        }).SetLoops(-1);
    }

    /// <summary>
    /// 칩 흡수 체크 시작
    /// </summary>
    public void CheckTraitChipAbsorbed()
    {
        
        
        _traitAbsorbCheckTween?.Kill();
        _traitAbsorbCheckTween = DOVirtual.DelayedCall(0.5f, () =>
        {
            if (IsTraitChipAbsorbed())
            {
                Debug.Log("칩 흡수 완료!");
                _traitAbsorbCheckTween.Kill();
                OnTraitChipAbsorbed();
            }
        }).SetLoops(-1);
    }

    public void CreateTraitChipForTutorial()
    {
        WatchController.Instance.SetCanOnHandStatusAll(true);
        HandStatusDetectScript.instance.SwitchIsMakeAble(false);// 플레이어 무기 
        GameManager.instance.chipCreator.Create3PiecesChip();//특성칩 생성 
    }
    /// <summary>
    /// 플레이어가 특성 UI 확인했는지 체크
    /// </summary>
    public void CheckPlayerSawTraitUi()
    {
        GameManager.instance.isTraitUiQuestOn = true;
        WatchController.Instance.SetCanOnHandStatusAll(true);
        _traitUiCheckTween?.Kill();
        _traitUiCheckTween = DOVirtual.DelayedCall(0.5f, () =>
        {
            if (HasPlayerSeenTraitUi())
            {
                Debug.Log("플레이어가 특성 UI를 확인했습니다.");
                _traitUiCheckTween.Kill();
                OnPlayerSawTraitUi();
            }
        }).SetLoops(-1);
    }

    // ---------------------- 조건 체크 함수 (여기서 실제 조건을 구현) ----------------------
    private bool IsWeaponCreated()
    {
        // 예시: 무기 매니저에서 무기가 하나라도 생성되면 true
        return PlayerStatus.instance._leftWeapon!=PlayerStatus.WeaponType.None||PlayerStatus.instance._rightWeapon!=PlayerStatus.WeaponType.None;
    }

    private bool IsPairingSuccess()
    {
        return GameManager.instance.isParingSuccess;
    }

    private bool IsTraitChipAbsorbed()
    {
        return WatchController.Instance.GetAbsorbedChipCount() > 0;
    }

    private bool HasPlayerSeenTraitUi()
    {
        return GameManager.instance.isTraitUiOn;
    }

    // ---------------------- 조건 충족 시 후속 처리 ----------------------
    private void OnWeaponCreated()
    {
        DialogueText.Instance.ShowDialogue(50);
        
        DOVirtual.DelayedCall(5f, () =>
        {
            DialogueText.Instance.ShowDialogue(23);
        });
        
    }

    private void OnPairingSuccess()
    {
       
        
        DialogueText.Instance.ShowDialogue(50);
        
        DOVirtual.DelayedCall(5f, () =>
        {
            DialogueText.Instance.ShowDialogue(27);
        });
    }
    private void OnTraitChipAbsorbed() {  
        DialogueText.Instance.ShowDialogue(50);
        
        DOVirtual.DelayedCall(5f, () =>
        {
            DialogueText.Instance.ShowDialogue(33);
        }); }
    private void OnPlayerSawTraitUi() {  
        DialogueText.Instance.ShowDialogue(50);
        
        DOVirtual.DelayedCall(5f, () =>
        {
            DialogueText.Instance.ShowDialogue(35);
        });}
}
