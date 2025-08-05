using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardUI : MonoBehaviour
{
    public AudioClip rewardSfx;
    public GameObject rewardUI;
    public TextMeshProUGUI rewardText;
    public GameObject rewardObject;

    private CanvasGroup canvasGroup;

    void Awake()
    {
        // rewardUI에 CanvasGroup이 없으면 자동 추가
        canvasGroup = rewardUI.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = rewardUI.AddComponent<CanvasGroup>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            ShowReward(ArmoryScript.instance.GetWeaponDatainDB("Short3"));
        }
    }

    public void ShowReward(WeaponData reward)
    {
        SoundManager.Instance.PlaySound(rewardSfx);//보상 수령 소리
        
        // 메시 변경
        MeshFilter meshFilter = rewardObject.GetComponent<MeshFilter>();
        meshFilter.mesh = reward.mesh;
       
        
        // 이름에 따라 텍스트 변경
        switch (reward.name)
        {
            case "Short2": rewardText.text = "톤파";  rewardObject.transform.localScale=Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "Short3": rewardText.text = "닌자 단검";
                rewardObject.transform.localScale = Vector3.one*0.75f;rewardObject.transform.rotation = Quaternion.Euler(270, 90, 90); break;
            case "Long2": rewardText.text = "카타나";  rewardObject.transform.localScale = Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "Long3": rewardText.text = "특수 장검";  rewardObject.transform.localScale = Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "Long4": rewardText.text = "망치";  rewardObject.transform.localScale = Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
        }
        
        // UI 활성화 및 alpha 초기화
        rewardUI.SetActive(true);
        canvasGroup.alpha = 1f;

        // 3초 후 1초 동안 페이드아웃 후 비활성화
        DOVirtual.DelayedCall(3f, () =>
        {
            canvasGroup.DOFade(0f, 1f)
                .OnComplete(() =>
                {
                    rewardUI.SetActive(false);
                });
        });
    }
}