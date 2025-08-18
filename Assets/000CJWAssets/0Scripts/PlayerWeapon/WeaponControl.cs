using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    public static WeaponControl instance { get; private set; }

    [Header("Weapon Equip SFX , VFX")]
    public AudioClip weaponCreateSfx;
    public Vector3 leftHandVelocity { get; private set; }
    public Vector3 rightHandVelocity { get; private set; }
    
    [Header("Weapon Equip Location")]
    private Vector3 _lastLeftPos;
    private Vector3 _lastRightPos;

    
    [Header("Weapon Equip Location")]
    public GameObject leftHand;
    public GameObject rightHand;


    public GameObject leftThrowObjectSlot;
    public GameObject rightThrowObjectSlot;
    
    public GameObject leftLongWordSlot;
    public GameObject rightLongWordSlot;
    
    [Header("Current Equiped Object")]
    [SerializeField]
    private GameObject _leftSpawnedWeapon;
    [SerializeField]
    private GameObject _rightSpawnedWeapon;
    
    
    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        instance = this;

        _lastLeftPos = leftHand.transform.position;
        _lastRightPos = rightHand.transform.position;
   
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (PlayerStatus.instance._leftWeapon==PlayerStatus.WeaponType.ThrowObject)
        {
            leftHandVelocity = (leftHand.transform.position - _lastLeftPos) / Time.deltaTime;
            _lastLeftPos = leftHand.transform.position;
            
            if ( leftHandVelocity.magnitude>= 2f)
            {
                
                
                if ((_leftSpawnedWeapon.GetComponent<DissolveController>().isFinised))
                {
                    
                    ThrowWeapon(true);
                }
            }
            
        }

        if (PlayerStatus.instance._rightWeapon==PlayerStatus.WeaponType.ThrowObject)
        {
            rightHandVelocity = (rightHand.transform.position - _lastRightPos) / Time.deltaTime;
            _lastRightPos = rightHand.transform.position;
            
            if (rightHandVelocity.magnitude >= 2f)
            {
                
                if ((_rightSpawnedWeapon.GetComponent<DissolveController>().isFinised))
                {
                    
                    ThrowWeapon(false);
                }
                
            }
        }
    }

    public void CreateWeapon(bool isLeftHand, PlayerStatus.WeaponType type)
    {
       
        //만약 장검상태에서 바꾼경우
        if (PlayerStatus.instance.CheckPlayerHasLongSword())// 장검을 장착중이라면 
        {
            if (type == PlayerStatus.WeaponType.None)
            {
                PlayerStatus.instance._leftWeapon = PlayerStatus.WeaponType.None;
                if (_leftSpawnedWeapon != null)
                {
                    _leftSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
                }

                PlayerStatus.instance._rightWeapon = PlayerStatus.WeaponType.None;

                if (_rightSpawnedWeapon != null)
                {
                    _rightSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
                }
            }
            else
            {
                return;
            }
           
        }



        if (isLeftHand)
        {
            PlayerStatus.instance._leftWeapon=PlayerStatus.WeaponType.None;
          
            if (_leftSpawnedWeapon != null)
            {
                _leftSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }
        }
        else
        {
            PlayerStatus.instance._rightWeapon=PlayerStatus.WeaponType.None;
            
            if (_rightSpawnedWeapon != null)
            {
                _rightSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }
        }

        if (type == PlayerStatus.WeaponType.None)
            return;
        if (PlayerStatus.instance.GetWeaponData(isLeftHand, type) == null)
            return;
        
        WeaponData data = PlayerStatus.instance.GetWeaponData(isLeftHand, type);
        
        SoundManager.Instance.PlaySound(weaponCreateSfx);

        if (isLeftHand) //왼손 무기 생성일때
        {
            
            //_leftSpawnedWeapon=PoolManager.Instance.GetFromPool(data.prefab.name);
            
            _leftSpawnedWeapon = Instantiate(data.prefab);

            if (type == PlayerStatus.WeaponType.ThrowObject)// 부모 설정
            {
                _leftSpawnedWeapon.transform.SetParent(leftThrowObjectSlot.transform);
                PlayerStatus.instance._leftWeapon = PlayerStatus.WeaponType.ThrowObject;
                
                if (WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.MakeBonusThrow, true))
                {
                    GameObject extraWeapon = Instantiate(data.prefab);
                    extraWeapon.transform.position = _leftSpawnedWeapon.transform.position + new Vector3(0.004f, 0.003f, 0);
                    extraWeapon.transform.rotation = _leftSpawnedWeapon.transform.rotation;
                    extraWeapon.transform.localScale = _leftSpawnedWeapon.transform.localScale;
                    extraWeapon.transform.SetParent(_leftSpawnedWeapon.transform);
                    extraWeapon.AddComponent<WeaponDamageTag>().InitSetting(data.damage,WatchController.WatchType.LeftWatch,data.type);
                    extraWeapon.AddComponent<DissolveController>().OnEffect(0.3f);
                }
                
            }
            else
            {
                _leftSpawnedWeapon.transform.SetParent(leftHand.transform); 
                _leftSpawnedWeapon.GetComponent<KnifeController>().knifeLocation = WatchController.WatchType.LeftWatch;
                PlayerStatus.instance._leftWeapon = PlayerStatus.WeaponType.ShortSword;
            }
            
            _leftSpawnedWeapon.transform.localPosition = data.leftPosOffset;
            _leftSpawnedWeapon.transform.localRotation = data.leftRotOffset;
            _leftSpawnedWeapon.transform.localScale = data.leftScale;
            
            
            _leftSpawnedWeapon.AddComponent<WeaponDamageTag>().InitSetting(data.damage,WatchController.WatchType.LeftWatch,data.type);
            _leftSpawnedWeapon.AddComponent<DissolveController>().OnEffect(0.3f);
            
        }
        else //오른손 무기 생성일때
        {
            
            //_rightSpawnedWeapon=PoolManager.Instance.GetFromPool(data.prefab.name);
            _rightSpawnedWeapon = Instantiate(data.prefab);
            if (type == PlayerStatus.WeaponType.ThrowObject)// 부모 설정
            {
                _rightSpawnedWeapon.transform.SetParent(rightThrowObjectSlot.transform);
                PlayerStatus.instance._rightWeapon = PlayerStatus.WeaponType.ThrowObject;
                
                if (WatchController.Instance.CheckIsContainType(ChipCreator.ChipType.MakeBonusThrow, false))
                {
                    GameObject extraWeapon = Instantiate(data.prefab);
                    extraWeapon.transform.position = _rightSpawnedWeapon.transform.position + new Vector3(0.004f,  0.003f, 0);
                    extraWeapon.transform.rotation = _rightSpawnedWeapon.transform.rotation;
                    extraWeapon.transform.localScale = _rightSpawnedWeapon.transform.localScale;
                    extraWeapon.transform.SetParent(_rightSpawnedWeapon.transform);
                    extraWeapon.AddComponent<WeaponDamageTag>().InitSetting(data.damage,WatchController.WatchType.RightWatch,data.type);
                    extraWeapon.AddComponent<DissolveController>().OnEffect(0.3f);
                }
            }
            else
            {
                _rightSpawnedWeapon.transform.SetParent(rightHand.transform);
                _rightSpawnedWeapon.GetComponent<KnifeController>().knifeLocation= WatchController.WatchType.RightWatch;
                PlayerStatus.instance._rightWeapon = PlayerStatus.WeaponType.ShortSword;
            }
            
            
            
            _rightSpawnedWeapon.transform.localPosition = data.rightPosOffset;
            _rightSpawnedWeapon.transform.localRotation = data.rightRotOffset;
            _rightSpawnedWeapon.transform.localScale = data.rightScale;

            
            
            _rightSpawnedWeapon.AddComponent<WeaponDamageTag>().InitSetting(data.damage,WatchController.WatchType.RightWatch,data.type);
            _rightSpawnedWeapon.AddComponent<DissolveController>().OnEffect(0.3f);
            
        }


        }


    public void EquipLongSword(bool isLeftHand)
    {
        //우선 양손에 장착되있는 무기 삭제 
        PlayerStatus.instance._leftWeapon=PlayerStatus.WeaponType.None; 
        if (_leftSpawnedWeapon != null)
        {
            _leftSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
        }
        PlayerStatus.instance._rightWeapon=PlayerStatus.WeaponType.None;
            
        if (_rightSpawnedWeapon != null)
        {
            _rightSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
        }
        
        WeaponData data = PlayerStatus.instance.GetWeaponData(isLeftHand, PlayerStatus.WeaponType.LongSword);
        
        if (isLeftHand) //왼손 무기 생성일때
        {
            
            _leftSpawnedWeapon = Instantiate(data.prefab);
            
            PlayerStatus.instance._leftWeapon = PlayerStatus.WeaponType.LongSword;
            PlayerStatus.instance._rightWeapon = PlayerStatus.WeaponType.LongSword;
            
           
            _leftSpawnedWeapon.AddComponent<WeaponDamageTag>().InitSetting(data.damage,WatchController.WatchType.LeftWatch,data.type);
            _leftSpawnedWeapon.AddComponent<LongSwordController>().Activate(true,data.leftPosOffset,data.leftRotOffset,data.leftScale);
            _leftSpawnedWeapon.AddComponent<DissolveController>().OnEffect(0.3f);

        }
        else //오른손 무기 생성일때
        {
            _rightSpawnedWeapon = Instantiate(data.prefab);
            
            PlayerStatus.instance._leftWeapon = PlayerStatus.WeaponType.LongSword;
            PlayerStatus.instance._rightWeapon = PlayerStatus.WeaponType.LongSword;
            
            
            
            _rightSpawnedWeapon.AddComponent<WeaponDamageTag>().InitSetting(data.damage,WatchController.WatchType.RightWatch,data.type);
            _rightSpawnedWeapon.AddComponent<LongSwordController>().Activate(false,data.rightPosOffset,data.rightRotOffset,data.rightScale);
            _rightSpawnedWeapon.AddComponent<DissolveController>().OnEffect(0.3f);
            
        }
    }
    
    
        private void ThrowWeapon(bool isLeftHand)
        {
            if (isLeftHand)
            {
                PlayerStatus.instance._leftWeapon = PlayerStatus.WeaponType.None;

                _leftSpawnedWeapon.AddComponent<ThrowObjectControll>().ThrowStart(leftHandVelocity);
                
                _leftSpawnedWeapon = null;
                
            }
            else
            {
                PlayerStatus.instance._rightWeapon = PlayerStatus.WeaponType.None;
                
                _rightSpawnedWeapon.AddComponent<ThrowObjectControll>().ThrowStart(rightHandVelocity);
                
                _rightSpawnedWeapon = null;
            }
            
            
        }


        public void SetSkillEffect(PlayerStatus.WeaponType weaponType,bool isLeftHand,int level)
        {
            if (weaponType == PlayerStatus.WeaponType.LongSword) //장검 이펙트 세팅 추가 원할때 
            {
                
            }
            else if (isLeftHand&&weaponType==PlayerStatus.WeaponType.ShortSword) //단검 이펙트 세팅 추가 원할때  왼손
            {
                if (_leftSpawnedWeapon == null)
                    return;
                switch (level)
                {
                    case 0:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0);
                        break;
                    case 1:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.01f);
                        break;
                    case 2:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.02f);
                        break;
                    case 3:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.03f);
                        break;
                    case 4:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.04f);
                        break;
                    case 5:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.05f);
                        break;
                    case 6:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.06f);
                        break;
                    case 7:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.07f);
                        break;
                    case 8:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.08f);
                        break;
                    case 9:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.09f);
                        break;
                    case 10:
                        _leftSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.1f);
                        break;
                }
                
                
            }
            else if (!isLeftHand&&weaponType==PlayerStatus.WeaponType.ShortSword)  //오른손
            {
                if (_rightSpawnedWeapon == null)
                    return;
                switch (level)
                {
                    case 0:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0);
                        break;
                    case 1:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.01f);
                        break;
                    case 2:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.02f);
                        break;
                    case 3:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.03f);
                        break;
                    case 4:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.04f);
                        break;
                    case 5:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.05f);
                        break;
                    case 6:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.06f);
                        break;
                    case 7:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.07f);
                        break;
                    case 8:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.08f);
                        break;
                    case 9:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.09f);
                        break;
                    case 10:
                        _rightSpawnedWeapon.GetComponent<SwordEffectController>().SetEffectScale(0.1f);
                        break;
                }
            }
            
            
        }
    }


   