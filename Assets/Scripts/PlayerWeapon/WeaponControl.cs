using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    public static WeaponControl instance { get; private set; }

    
    public GameObject throwEffect;
    public GameObject throwHitEffect;
    
    public GameObject leftHand;
    public GameObject rightHand;


    public GameObject leftThrowObjectSlot;
    public GameObject rightThrowObjectSlot;
    
    private GameObject _leftSpawnedWeapon;
    private GameObject _rightSpawnedWeapon;

    private bool _isLeftEquipThrowObject; 
    private bool _isRightEquipThrowObject; 
    
    public Vector3 leftHandVelocity { get; private set; }
    public Vector3 rightHandVelocity { get; private set; }
    
    private Vector3 _lastLeftPos;
    private Vector3 _lastRightPos;

    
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
        
        DontDestroyOnLoad(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
        
        if (_isLeftEquipThrowObject)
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

        if (_isRightEquipThrowObject)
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
        

        if (isLeftHand)
        {
            _isLeftEquipThrowObject = false;
            if (_leftSpawnedWeapon != null)
            {
                _leftSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }
        }
        else
        {
            _isRightEquipThrowObject = false;
            if (_rightSpawnedWeapon != null)
            {
                _rightSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }
        }

        if (type == PlayerStatus.WeaponType.None)
            return;
        
        WeaponData data = PlayerStatus.instance.GetWeaponData(isLeftHand, type);
        


        if (isLeftHand) //왼손 무기 생성일때
        {
            
            _leftSpawnedWeapon = Instantiate(data.prefab);

            if (type == PlayerStatus.WeaponType.ThrowObject)// 부모 설정
            {
                _leftSpawnedWeapon.transform.SetParent(leftThrowObjectSlot.transform);
                _isLeftEquipThrowObject = true;
            }
            else
            {
                _leftSpawnedWeapon.transform.SetParent(leftHand.transform); 
                
            }
            
            _leftSpawnedWeapon.transform.localPosition = data.leftPosOffset;
            _leftSpawnedWeapon.transform.localRotation = data.leftRotOffset;
            _leftSpawnedWeapon.transform.localScale = data.leftScale;
            
            
            _leftSpawnedWeapon.AddComponent<DissolveController>().OnEffect(0.3f);

        }
        else //오른손 무기 생성일때
        {
            _rightSpawnedWeapon = Instantiate(data.prefab);
            
            
            if (type == PlayerStatus.WeaponType.ThrowObject)// 부모 설정
            {
                _rightSpawnedWeapon.transform.SetParent(rightThrowObjectSlot.transform);
                _isRightEquipThrowObject = true;
            }
            else
            {
                _rightSpawnedWeapon.transform.SetParent(rightHand.transform);
                
            }
            
            
            
            _rightSpawnedWeapon.transform.localPosition = data.rightPosOffset;
            _rightSpawnedWeapon.transform.localRotation = data.rightRotOffset;
            _rightSpawnedWeapon.transform.localScale = data.rightScale;
            
            
            _rightSpawnedWeapon.AddComponent<DissolveController>().OnEffect(0.3f);
            
        }


        }

        private void ThrowWeapon(bool isLeftHand)
        {
            if (isLeftHand)
            {
                _isLeftEquipThrowObject = false;

                _leftSpawnedWeapon.AddComponent<ThrowObjectControll>().ThrowStart(leftHandVelocity);
                
                _leftSpawnedWeapon = null;
                
            }
            else
            {
                _isRightEquipThrowObject = false;
                
                _rightSpawnedWeapon.AddComponent<ThrowObjectControll>().ThrowStart(rightHandVelocity);
                
                _rightSpawnedWeapon = null;
            }
            
            
        }
    }


   