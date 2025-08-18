using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponCreator : MonoBehaviour
{
    public DisplayWeapon displayWeapon;
    
    [Header("Setting")]
    [SerializeField]
    private Transform _playerCamera;
    [SerializeField]
    private Vector3 _originPosition;
    [SerializeField]
    private float _moveSpeed = 2f;
    [SerializeField]
    private float _moveDistance = 0.7f;
    [SerializeField]
    private bool _isPlayerHave;
    [SerializeField]
    private bool _hasTargetPos = false;
    [SerializeField]
    private Vector3 _triggeredTargetPos;
    [Header("WeaponSet")]
    private WeaponData myData;
    public Material holoMaterial;
    public GameObject ableVFX;//무기가 불가능할때 생기는 안개
    public GameObject disableVFX;//무기가 불가능할때 생기는 안개
    public Renderer weaponRenderer; //무기의 랜더러  
    public DisPlayWeaponInteract displayInteract;
    

    // Start is called before the first frame update
    void Start()
    {
        _playerCamera = Camera.main.transform;
        _originPosition = transform.position;
        InitSetting();
    }
 
    // Update is called once per frame
  

    void Update()
    {
        Vector3 dirToWeapon = (transform.position - _playerCamera.position).normalized;
        float dot = Vector3.Dot(_playerCamera.forward, dirToWeapon);

        if (dot > 0.8f) // 플레이어가 바라보기 시작했을 때
        {
            if (!_hasTargetPos && dot > 0.99f)
            {
                // dot이 거의 1일 때만 이동 목표 위치 기록
                _triggeredTargetPos = _playerCamera.position + _playerCamera.forward.normalized * _moveDistance;
                _hasTargetPos = true;
            }

            if (_hasTargetPos)
            {
                displayWeapon.enabled = false;
                transform.position = Vector3.Lerp(transform.position,_triggeredTargetPos, Time.deltaTime * _moveSpeed);
            }
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, _originPosition, Time.deltaTime * _moveSpeed);

            if (transform.position == _originPosition)
            {
                displayWeapon.enabled = true;
                _hasTargetPos = false; // 원위치에서 초기화
            }
        }
    }


    public void InitSetting()
    {
        if (GameManager.instance.currentplayerData.CheckIsCollected(myData.name))//현재 플레이어가 소유한 무기라면
        {
            ableVFX.SetActive(true);
            disableVFX.SetActive(false);
            displayInteract.SetInteract(true);
        }
        else//현재 가지고 있지 않다면 
        {
            weaponRenderer.material=holoMaterial;
            ableVFX.SetActive(false);
            disableVFX.SetActive(true);
            displayInteract.SetInteract(false);
        }
        
    }


    public void RecognizedHand(bool isLeft) // 현재 주먹을 쥔 손이 들어온 상태 
    {
        
        PlayerStatus.instance.EquipNewWeapon(isLeft,myData.type,myData); //해당 무기를 현재 장착 슬롯에 갈아 끼우고

        
        //현재 플레이어 데이터에 업데이트 
        if (isLeft)//왼손이라면
        {
            switch (myData.type)
            {
                case PlayerStatus.WeaponType.LongSword:
                {
                    if (myData.name == "Long1")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 0;
                    }
                    else if (myData.name == "Long2")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 1;
                    }
                    else if (myData.name == "Long3")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 2;
                    }
                    else if (myData.name == "Long4")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 3;
                    }
                    break;
                }
                case PlayerStatus.WeaponType.ShortSword:
                {
                    if (myData.name == "Short1")
                    {
                        GameManager.instance.currentplayerData.SeletedShortL = 0;
                    }
                    else if (myData.name == "Short2")
                    {
                        GameManager.instance.currentplayerData.SeletedShortL = 1;
                    }
                    else if (myData.name == "Short3")
                    {
                        GameManager.instance.currentplayerData.SeletedShortL = 2;
                    }
                    break;
                }
                case PlayerStatus.WeaponType.ThrowObject:
                    GameManager.instance.currentplayerData.SeletedThrowL = 0;
                    break;
            }
        }
        else//오른손이라면
        {
            switch (myData.type)
            {
                case PlayerStatus.WeaponType.LongSword:
                {
                    if (myData.name == "Long1")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 0;
                    }
                    else if (myData.name == "Long2")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 1;
                    }
                    else if (myData.name == "Long3")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 2;
                    }
                    else if (myData.name == "Long4")
                    {
                        GameManager.instance.currentplayerData.SeletedLong = 3;
                    }
                    break;
                }
                case PlayerStatus.WeaponType.ShortSword:
                {
                    if (myData.name == "Short1")
                    {
                        GameManager.instance.currentplayerData.SeletedShortR = 0;
                    }
                    else if (myData.name == "Short2")
                    {
                        GameManager.instance.currentplayerData.SeletedShortR = 1;
                    }
                    else if (myData.name == "Short3")
                    {
                        GameManager.instance.currentplayerData.SeletedShortR = 2;
                    }
                    break;
                }
                case PlayerStatus.WeaponType.ThrowObject:
                    GameManager.instance.currentplayerData.SeletedThrowR = 0;
                    break;
            }
        }
        
            
            
            
        WeaponControl.instance.CreateWeapon(isLeft, myData.type); //현재 손에 칼을 만든다
      
    }
    
    private bool IsPlayerLookingAtMe()
    {
        Vector3 dirToWeapon = (transform.position - _playerCamera.position).normalized;
        float dot = Vector3.Dot(_playerCamera.forward, dirToWeapon);
        return dot > 0.98f; // 1에 가까울수록 정면, 0.7 정도면 약간 시야에 들어올 때
    }

}
