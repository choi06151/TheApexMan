
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;


public class RewardUI : MonoBehaviour
{
    public AudioClip rewardSfx;
    public GameObject rewardUI;
    public TextMeshProUGUI rewardText;
    public GameObject rewardObject;

    private CanvasGroup _canvasGroup;

    void Awake()
    {
        // rewardUI에 CanvasGroup이 없으면 자동 추가
        _canvasGroup = rewardUI.GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = rewardUI.AddComponent<CanvasGroup>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            //ShowReward(ArmoryScript.instance.GetWeaponDatainDB("ThrowObject1"),true);  보상 한개 사용 예시
            
            
            // List<WeaponData> getWeapons = new List<WeaponData>(); 여러개 보상 획득 예시
            // getWeapons.Add(ArmoryScript.instance.GetWeaponDatainDB("Long2"));
            // getWeapons.Add(ArmoryScript.instance.GetWeaponDatainDB("Long1"));
            // ShowRewards(getWeapons);
        }
    }

    public void ShowReward(WeaponData reward,bool isSingle)
    {
        SoundManager.Instance.PlaySound(rewardSfx);//보상 수령 소리
        
        // 메시 변경
        MeshFilter meshFilter = rewardObject.GetComponent<MeshFilter>();
        meshFilter.mesh = reward.mesh;
       
        
        // 이름에 따라 텍스트 변경
        switch (reward.name)
        {
            case "Short1": rewardText.text = "기본 단검";  rewardObject.transform.localScale=Vector3.one*0.2f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "Short2": rewardText.text = "톤파";  rewardObject.transform.localScale=Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "Short3": rewardText.text = "닌자 단검";
                rewardObject.transform.localScale = Vector3.one*0.75f;rewardObject.transform.rotation = Quaternion.Euler(270, 90, 90); break;
            case "Long1": rewardText.text = "기본 장검";  rewardObject.transform.localScale = Vector3.one*0.45f;rewardObject.transform.rotation = Quaternion.Euler(270, 90, 90); break;
            case "Long2": rewardText.text = "카타나";  rewardObject.transform.localScale = Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "Long3": rewardText.text = "특수 장검";  rewardObject.transform.localScale = Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "Long4": rewardText.text = "망치";  rewardObject.transform.localScale = Vector3.one*0.05f;rewardObject.transform.rotation = Quaternion.Euler(0, 90, 0); break;
            case "ThrowObject1": rewardText.text = "기본 표창";  rewardObject.transform.localScale = Vector3.one*0.75f;rewardObject.transform.rotation = Quaternion.Euler(270, 90, 90); break;
        }
        
        // UI 활성화 및 alpha 초기화
        rewardUI.SetActive(true);
        _canvasGroup.alpha = 1f;

        float delaytime;
        float fadeTime;
        if (isSingle) // 하나만 얻는거라면 
        {
            delaytime = 3;
            fadeTime = 1;
        }
        else //여러개 얻는거라면 
        {
            delaytime = 2;
            fadeTime = 0.1f;
        }
        // 3초 후 1초 동안 페이드아웃 후 비활성화
        DOVirtual.DelayedCall(delaytime, () =>
        {
            _canvasGroup.DOFade(0f, fadeTime)
                .OnComplete(() =>
                {
                    rewardUI.SetActive(false);
                });
        });
    }


    public void ShowRewards(List<WeaponData> rewards) //여러개 보여주고싶을떄 
    {

        float delay = 0f;
        foreach (var reward in rewards)
        {
            DOVirtual.DelayedCall(delay, () =>
            {
                ShowReward(reward,false);
            });
            delay += 2.5f; // 3초 간격
        }
    }
}