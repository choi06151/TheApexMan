using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponCreator : MonoBehaviour
{

    private bool _isPlayerHave;
    [SerializeField]
    private WeaponData myData;

    private Material _originMaterial;
    public Material holoMaterial;
    public GameObject ableVFX;//무기가 불가능할때 생기는 안개
    public GameObject disableVFX;//무기가 불가능할때 생기는 안개
    public Renderer weaponRenderer; //무기의 랜더러  

   
    // Start is called before the first frame update
    void Start()
    {
        _originMaterial=GetComponent<Renderer>().material;//최초 메테리얼저장
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitSetting()
    {
        if (GameManager.instance.playerData.CheckIsCollected(myData))//현재 플레이어가 소유한 무기라면
        {
            ableVFX.SetActive(true);
            disableVFX.SetActive(false);
        }
        else//현재 가지고 있지 않다면 
        {
            weaponRenderer.material=holoMaterial;
            ableVFX.SetActive(false);
            disableVFX.SetActive(true);
        }
        
    }


    public void RecognizedHand(bool isLeft) // 현재 주먹을 쥔 손이 들어온 상태 
    {
        PlayerStatus.instance.GetWeaponData(isLeft,myData.type); //해당 무기를 현재 장착 슬롯에 갈아 끼우고
        
    }
}
