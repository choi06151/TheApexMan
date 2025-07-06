using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChipDisplay : MonoBehaviour
{
    private Transform cameraTransform;


    public TextMeshProUGUI name;
    public TextMeshProUGUI context;
    public Image icon;
    [SerializeField] private List<Sprite> _iconList = new List<Sprite>();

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


    public void InitSet(ChipCreator.ChipType input)
    {
        switch (input)
        {
            case ChipCreator.ChipType.AddLongDamage:
            {
                name.text = "공격력";
                context.text = "장검 공격의 데미지가 0.5% 증가합니다";
                icon.sprite = _iconList[0];
                break;
            }
            case ChipCreator.ChipType.AddMaxHp:
            {
                name.text = "생명력";
                context.text = "최대 체력이 0.5퍼 증가합니다";
                icon.sprite = _iconList[1];
                break;
            }
            case ChipCreator.ChipType.AddThrowDamage:
            {
                name.text = "투척력";
                context.text = "투척 공격의 데미지가 0.5% 증가합니다";
                icon.sprite = _iconList[2];
                break;
            }
            case ChipCreator.ChipType.AddShortDamage:
            {
                name.text = "공격력";
                context.text = "단검 공격의 데미지가 0.5% 증가합니다";
                icon.sprite = _iconList[3];
                break;
            }
            case ChipCreator.ChipType.ApplyAbsorbFuntion:
            {
                name.text = "흡수";
                context.text = "입힌 데미지의 0.1% 만큼 체력을 회복합니다";
                icon.sprite = _iconList[4];
                break;
            }
            case ChipCreator.ChipType.LongSwordEnhancer:
            {
                name.text = "장검 전용";
                context.text = "장검을 사용하여 공격을 하지 않는 동안 1초마다 0.1%씩 다음 공격의 데미지가 강화됩니다 (최대: 5%) ";
                icon.sprite = _iconList[5];
                break;
            }
            case ChipCreator.ChipType.MakeBonusThrow:
            {
                name.text = "투척 전용";
                context.text = "사용되는 투척무기의 개수가 1개 증가합니다";
                icon.sprite = _iconList[6];
                break;
            }
            case ChipCreator.ChipType.ParingFailAttackFeedBack:
            {
                name.text = "패링 전용";
                context.text = "패링을 실패할 경우 플레이어 주변으로 강력한 전자기파를 내뿜어 적들을 넉백 시킵니다";
                icon.sprite = _iconList[7];
                break;
            }
            case ChipCreator.ChipType.ParingFailDefenseFeedBack:
            {
                name.text = "패링 전용";
                context.text = "패링을 실패할 경우 플레이어가 3초동안 무적상태가 됩니다";
                icon.sprite = _iconList[8];
                break;
            }
            case ChipCreator.ChipType.ShortSwordEnhancer:
            {
                name.text = "단검 전용";
                context.text = "단검의 공격이 3초안에 끊기지 않고 이어졌다면 공격마다 0.1%씩 데미지가 강화됩나다 (최대:5%)";
                icon.sprite = _iconList[9];
                break;
            }


        }
    }
}

