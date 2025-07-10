using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponCreator : MonoBehaviour
{
    public DisplayWeapon displayWeapon;
    private Transform playerCamera;
    private Vector3 originPosition;
    public float moveSpeed = 2f;
    private float moveDistance = 0.7f;
    private bool _isPlayerHave;
    [SerializeField]
    private WeaponData myData;

    public Material originMaterial;
    public Material holoMaterial;
    public GameObject ableVFX;//무기가 불가능할때 생기는 안개
    public GameObject disableVFX;//무기가 불가능할때 생기는 안개
    public Renderer weaponRenderer; //무기의 랜더러  
    public DisPlayWeaponInteract displayInteract;
    private bool isTriggered = false;
    private bool hasTargetPos = false;
    private Vector3 triggeredTargetPos;
    // Start is called before the first frame update
    void Start()
    {
        playerCamera = Camera.main.transform;
        originPosition = transform.position;
        InitSetting();
    }
 
    // Update is called once per frame
  

    void Update()
    {
        Vector3 dirToWeapon = (transform.position - playerCamera.position).normalized;
        float dot = Vector3.Dot(playerCamera.forward, dirToWeapon);

        if (dot > 0.8f) // 플레이어가 바라보기 시작했을 때
        {
            if (!hasTargetPos && dot > 0.99f)
            {
                // dot이 거의 1일 때만 이동 목표 위치 기록
                triggeredTargetPos = playerCamera.position + playerCamera.forward.normalized * moveDistance;
                hasTargetPos = true;
            }

            if (hasTargetPos)
            {
                displayWeapon.enabled = false;
                transform.position = Vector3.Lerp(transform.position, triggeredTargetPos, Time.deltaTime * moveSpeed);
            }
        }
        else
        {
            transform.position = Vector3.Lerp(transform.position, originPosition, Time.deltaTime * moveSpeed);

            if (transform.position == originPosition)
            {
                displayWeapon.enabled = true;
                hasTargetPos = false; // 원위치에서 초기화
            }
        }
    }


    public void InitSetting()
    {
        if (GameManager.instance.playerData.CheckIsCollected(myData))//현재 플레이어가 소유한 무기라면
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
        WeaponControl.instance.CreateWeapon(isLeft, myData.type);
      
    }
    
    private bool IsPlayerLookingAtMe()
    {
        Vector3 dirToWeapon = (transform.position - playerCamera.position).normalized;
        float dot = Vector3.Dot(playerCamera.forward, dirToWeapon);
        return dot > 0.98f; // 1에 가까울수록 정면, 0.7 정도면 약간 시야에 들어올 때
    }

}
