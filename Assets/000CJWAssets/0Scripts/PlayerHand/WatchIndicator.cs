using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class WatchIndicator : MonoBehaviour
{
    public Transform vfxSlot;
    public WatchController.WatchType watchType;
    
    public LeftWatch leftWatch;
    public RightWatch rightWatch;
    private List<ChipCreator.ChipType> _collectedChips = new List<ChipCreator.ChipType>();

    public AudioClip getTraitChipSfx;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void MakeVFX()
    {
        GameObject makeEffect=PoolManager.Instance.GetFromPool("ThrowHitVFX");
        makeEffect.transform.position=vfxSlot.localPosition;
        makeEffect.transform.rotation=vfxSlot.rotation;

        DOVirtual.DelayedCall(1, () =>
        {
            makeEffect.GetComponent<Poolable>().ReturnToPool();
        });
        
    }

    public void GetChip(ChipCreator.ChipType InputChip) // 해당 특성 획득
    {
        SoundManager.Instance.PlaySound(getTraitChipSfx);//특성칩 획득 소리
        
        _collectedChips.Add((InputChip));
        if (InputChip == ChipCreator.ChipType.LongSwordEnhancer)
        {
            leftWatch.MakeChipList(InputChip);
            rightWatch.MakeChipList(InputChip);
            WatchController.Instance.GetNewChip(InputChip,true);
            WatchController.Instance.GetNewChip(InputChip,false);
            GameManager.instance.chipCreator.RemoveSpawnedChips();
            return;
        }
            
        if (watchType==WatchController.WatchType.LeftWatch) //만약 왼손이였다면 
        {
            leftWatch.MakeChipList(InputChip);
            WatchController.Instance.GetNewChip(InputChip,true);
        }
        else
        {
            rightWatch.MakeChipList(InputChip);
            WatchController.Instance.GetNewChip(InputChip,false);
        }
        
        GameManager.instance.chipCreator.RemoveSpawnedChips();//나머지 칩들 제거
    }

    public void SetCanOnHandStatus(bool isOn)
    {
        if (watchType == WatchController.WatchType.LeftWatch)
        {
            leftWatch.isCanOn = isOn;   
        }
        else
        {
            
            rightWatch.isCanOn = isOn;
        }
    }

    
}
