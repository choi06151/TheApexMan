using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WatchController : MonoBehaviour
{

    public enum WatchType
    {
        LeftWatch,
        RightWatch,
    }

    public static WatchController Instance { get; private set; }

    private List<(ChipCreator.ChipType chipType, WatchType watchType)> _collectedChips
        = new List<(ChipCreator.ChipType, WatchType)>();
    
    [SerializeField]private List<HandUIAttackStat> UILists = new List<HandUIAttackStat>();
    [SerializeField] private List<WatchIndicator> _watchIndicators = new List<WatchIndicator>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

    }

    void Start()
    {
 
       // UILists = new List<HandUIAttackStat>(FindObjectsOfType<HandUIAttackStat>());

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void GetNewChip(ChipCreator.ChipType chipType, bool isLeft)
    {
        WatchType type = isLeft ? WatchType.LeftWatch : WatchType.RightWatch;
        _collectedChips.Add((chipType, type));
        ApplyChipAbility(chipType, isLeft);
    }

    public bool CheckIsContainType(ChipCreator.ChipType inputChip, bool isLeft) // 해당 특성을 현재 보유하고 있는지 확인 
    {
        WatchType type = isLeft ? WatchType.LeftWatch : WatchType.RightWatch;
        return _collectedChips.Contains((inputChip, type));
    }


    public void ApplyChipAbility(ChipCreator.ChipType chipType, bool isLeft)
    {
        WatchType type = isLeft ? WatchType.LeftWatch : WatchType.RightWatch;
        PlayerStatus stat = PlayerStatus.instance;

        switch (chipType)
        {
            case ChipCreator.ChipType.AddLongDamage:
            {
                stat.SetStatValue(0.5f, PlayerStatus.WeaponType.LongSword, type);

                break;
            }
            case ChipCreator.ChipType.AddShortDamage:
            {
                stat.SetStatValue(0.5f, PlayerStatus.WeaponType.ShortSword, type);
                break;
            }
            case ChipCreator.ChipType.AddThrowDamage:
            {
                stat.SetStatValue(0.5f, PlayerStatus.WeaponType.ThrowObject, type);
                break;
            }
            case ChipCreator.ChipType.AddMaxHp:
            {
                stat.SetMaxHpValue(200);

                break;
            }
            case ChipCreator.ChipType.ShortSwordEnhancer:
            {
                PlayerStatus.instance.damageController.OnShortEnhancer(isLeft); // 콤보 데미지 키기
                break;
            }
            case ChipCreator.ChipType.LongSwordEnhancer:
            {
                PlayerStatus.instance.damageController.OnLongEnhancer();
                break;
            }
            case ChipCreator.ChipType.ParingFailAttackFeedBack:
            {
                PlayerStatus.instance.damageController.OnParingFeedBack();
                break;
            }
            case ChipCreator.ChipType.ParingFailDefenseFeedBack:
            {
                PlayerStatus.instance.damageController.OnParingDefense();
                break;
            }
    }
        
        
    }

    public void UpdateAllAttackUIStat()
    {
        foreach (var UI in UILists)
        {
            UI.UpdateText();
        }
    }
    public void SetCanOnHandStatusAll(bool canOn)
    {
        foreach (var watchIndicator in _watchIndicators)
        {
            watchIndicator.SetCanOnHandStatus(canOn);
        }
    }

    public int GetAbsorbedChipCount()
    {
        return _collectedChips.Count;
    }
}
