using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class WeaponControl : MonoBehaviour
{
    public static WeaponControl instance { get; private set; }


    public Transform longSwordGripTransform;

    public GameObject leftHand;
    public GameObject rightHand;


    public GameObject leftThrowObjectSlot;
    public GameObject rightThrowObjectSlot;
    
    private GameObject _leftSpawnedWeapon;
    private GameObject _rightSpawnedWeapon;

    private bool _isLongSword;
    private bool _isLeftLongSword;

    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }


        instance = this;

        DontDestroyOnLoad(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // if (_isLongSword)
        // {
        //     Vector3 leftPos = leftHand.transform.position;
        //     Vector3 rightPos = rightHand.transform.position;
        //     Vector3 center = (leftPos + rightPos) / 2f;
        //     Vector3 dir = (rightPos - leftPos).normalized;
        //     Vector3 up = Vector3.up; // 혹은 오른손의 up 벡터
        //
        //     Quaternion rot = Quaternion.LookRotation(dir, up);
        //     if (_isLeftLongSword)
        //     {
        //         _leftSpawnedWeapon.transform.SetPositionAndRotation(center, rot);
        //     }
        //     else
        //     {
        //         _rightSpawnedWeapon.transform.SetPositionAndRotation(center, rot);
        //     }
        //
        // }
    }

    public void CreateWeapon(bool isLeftHand, PlayerStatus.WeaponType type)
    {
        _isLongSword = false;

        if (type == PlayerStatus.WeaponType.LongSword) //우선 가진 무기를 전부 삭제
        {
            if (_leftSpawnedWeapon != null)
            {
                _leftSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }

            if (_rightSpawnedWeapon != null)
            {
                _rightSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }

        }


        if (isLeftHand)
        {
            if (_leftSpawnedWeapon != null)
            {
                _leftSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }
        }
        else
        {
            if (_rightSpawnedWeapon != null)
            {
                _rightSpawnedWeapon.GetComponent<DissolveController>().OffEffect(0.2f);
            }
        }

        WeaponData data = PlayerStatus.instance.GetWeaponData(isLeftHand, type);
        


        if (isLeftHand) //왼손 무기 생성일때
        {
            _leftSpawnedWeapon = Instantiate(data.prefab);

            if (type == PlayerStatus.WeaponType.ThrowObject)// 부모 설정
            {
                _leftSpawnedWeapon.transform.SetParent(leftThrowObjectSlot.transform);
                
            }
            else
            {
                _leftSpawnedWeapon.transform.SetParent(leftHand.transform); 
                
            }
            
            _leftSpawnedWeapon.transform.localPosition = data.leftPosOffset;
            _leftSpawnedWeapon.transform.localRotation = data.leftRotOffset;
            _leftSpawnedWeapon.transform.localScale = data.leftScale;
            
            
           


            _leftSpawnedWeapon.transform.localScale = data.leftScale;
            // if (type == PlayerStatus.WeaponType.ThrowObject)
            // {
            //     ConfigurableJoint joint = leftThrowObjectSlot.GetComponent<ConfigurableJoint>();
            //     joint.connectedBody = _leftSpawnedWeapon.GetComponent<Rigidbody>();
            // }
            // else
            // {
            //     ConfigurableJoint joint = leftHand.GetComponent<ConfigurableJoint>();
            //     joint.connectedBody = _leftSpawnedWeapon.GetComponent<Rigidbody>();
            // }
            
            
            _leftSpawnedWeapon.GetComponent<DissolveController>().OnEffect(0.5f);
         
            // if (type == PlayerStatus.WeaponType.LongSword)
            // {
            //     _isLeftLongSword = true;
            //     _isLongSword = true;
            //     _leftSpawnedWeapon.transform.SetParent(null);
            // }

        }
        else //오른손 무기 생성일때
        {
            _rightSpawnedWeapon = Instantiate(data.prefab);
            
            
            if (type == PlayerStatus.WeaponType.ThrowObject)// 부모 설정
            {
                _rightSpawnedWeapon.transform.SetParent(rightThrowObjectSlot.transform); 
                
            }
            else
            {
                _rightSpawnedWeapon.transform.SetParent(rightHand.transform);
                
            }
            
            
            
            _rightSpawnedWeapon.transform.localPosition = data.rightPosOffset;
            _rightSpawnedWeapon.transform.localRotation = data.rightRotOffset;
            _rightSpawnedWeapon.transform.localScale = data.rightScale;
            
            

            // if (type == PlayerStatus.WeaponType.ThrowObject)
            // {
            //     ConfigurableJoint joint = rightThrowObjectSlot.GetComponent<ConfigurableJoint>();
            //     joint.connectedBody = _rightSpawnedWeapon.GetComponent<Rigidbody>();
            // }
            // else
            // {
            //         ConfigurableJoint joint = leftHand.GetComponent<ConfigurableJoint>();
            //         joint.connectedBody = _leftSpawnedWeapon.GetComponent<Rigidbody>();
            // }
            
            
            
            _rightSpawnedWeapon.GetComponent<DissolveController>().OnEffect(0.5f);
            // if (type == PlayerStatus.WeaponType.LongSword)
            // {
            //     _isLeftLongSword = false;
            //     _isLongSword = true;
            //     _leftSpawnedWeapon.transform.SetParent(null);
            // }
        }


        }
    }


   