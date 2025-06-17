using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HandStatusDetectScript : MonoBehaviour
{
    public enum HandGesture { None, Fist, Scissors, Open }
    
    [SerializeField]public OVRHand leftHand;
    [SerializeField]public Transform leftHandWrist;
    
    private HandGesture _leftPrivateGesture = HandGesture.None;
    private HandGesture _leftCurrentGesture = HandGesture.None;
    private HandGesture _leftDetectedGesture = HandGesture.None;
    //손가락이 펴져있으면 false 접어져 있으면 true
    private bool _leftIndex = false;
    private bool _leftMiddle = false;
    private bool _leftRing = false;
    
    [SerializeField]public OVRHand rightHand;
    [SerializeField]public Transform rightHandWrist;
    
    private HandGesture _rightPrivateGesture = HandGesture.None;
    private HandGesture _rightCurrentGesture = HandGesture.None;
    private HandGesture _rightDetectedGesture = HandGesture.None;
    
    private bool _rightIndex = false;
    private bool _rightMiddle = false;
    private bool _rightRing = false;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    { 
        
        
        if (0.5> leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Index)) //접어진다면
        {
            _leftIndex = true;
        }
        else
        {
            _leftIndex = false;
        }
        if (0.3 > leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle)) //접어진다면
        {
            _leftMiddle = true;
        }
        else
        {
            _leftMiddle = false;
        }
        if (0.0001 > leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring)) //접어진다면
        {
            _leftRing = true;
        }
        else
        {
            _leftRing = false;
        }

        if (_leftIndex && _leftMiddle && _leftRing) //전부 접었을때
        {
            _leftDetectedGesture= HandGesture.Open;
        }
        else if (_leftIndex && _leftMiddle && !_leftRing) //가위 
        {
            _leftDetectedGesture = HandGesture.Scissors;
        }
        else if (!_leftIndex && !_leftMiddle && !_leftRing) //보 
        {
            _leftDetectedGesture = HandGesture.Fist;
        }


    
       
        if (0.5> rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Index)) //접어진다면
        {
            _rightIndex = true;
        }
        else
        {
            _rightIndex = false;
        }
        if (0.3 > rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle)) //접어진다면
        {
            _rightMiddle = true;
        }
        else
        {
            _rightMiddle = false;
        }
        if (0.0001 > rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring)) //접어진다면
        {
            _rightRing = true;
        }
        else
        {
            _rightRing = false;
        }

        if (_rightIndex && _rightMiddle && _rightRing) //전부 접었을때
        {
            _rightDetectedGesture= HandGesture.Open;
        }
        else if (_rightIndex && _rightMiddle && !_rightRing) //가위 
        {
            _rightDetectedGesture = HandGesture.Scissors;
        }
        else if (!_rightIndex && !_rightMiddle && !_rightRing) //보 
        {
            _rightDetectedGesture = HandGesture.Fist;
        }
        //rightHand.GetFingerIsPinching(OVRHand.HandFinger.Ring)

        if (_leftDetectedGesture != _leftCurrentGesture)
        {
            _leftPrivateGesture = _leftCurrentGesture;
            _leftCurrentGesture=_leftDetectedGesture;
            
            CheckCanModifyWeapon(true);
            return;
        }
        
        
        
        
        if (_rightDetectedGesture != _rightCurrentGesture)//이전과 다른 새로운 제스쳐가 들어온다면
        {
           
            _rightPrivateGesture=_rightCurrentGesture;
            _rightCurrentGesture=_rightDetectedGesture;
            
            CheckCanModifyWeapon(false);
            return;
        }
        
      
        
        
        
        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            /*
            Debug.Log(rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Index));
            Debug.Log(_rightIndex);
            Debug.Log("_rightIndex");
            Debug.Log(rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle));
            Debug.Log(_rightMiddle);
            Debug.Log("_rightMiddle");
            Debug.Log(rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring));
            Debug.Log(_rightRing);
            Debug.Log("_rightring");
            Debug.Log(_rightDetectedGesture);
            */
            PlayerStatus.instance.Testsetting();
        }
        
    }

    public void CheckCanModifyWeapon(bool isLeftChange)
    {
        Vector3 leftFistPos  = leftHandWrist.position;   // 필요하면 leftHandPointerPose.position 등으로 교체
        Vector3 rightFistPos = rightHandWrist.position;

        // 거리 계산
        float fistDistance = Vector3.Distance(leftFistPos, rightFistPos);
       
        // 가까우면 true
        const float closeThreshold = 0.2f; 
        // 15 cm 정도(원하시는 값으로 조절)
		Debug.Log(fistDistance);
		
		if(isLeftChange) //왼손 변화라면 왼손만 
		{		

 			switch (_leftCurrentGesture)
 	           {
                case HandGesture.Open:
                {
                    WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.None);
                    break;
                }
                case HandGesture.Fist:
                {
                    if (_leftCurrentGesture == HandGesture.Fist && _rightCurrentGesture == HandGesture.Fist&&fistDistance<=closeThreshold) //둘다 주먹이고 거리가 엄청 가깝다면 
                    {
                        WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.LongSword);
                    }
                    else
                    {
                        WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.ShortSword);
                       
                    }
                    
                    break;
                }
                case HandGesture.Scissors:
                {
                    WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.ThrowObject);
                    break;
                }
            }
        }
		else
		{
            switch (_rightCurrentGesture)
            {
                case HandGesture.Open:
                {
                    WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.None);
                    break;
                }
                case HandGesture.Fist:
                {
                    if (_leftCurrentGesture == HandGesture.Fist && _rightCurrentGesture == HandGesture.Fist&&fistDistance<=closeThreshold) //둘다 주먹이고 거리가 엄청 가깝다면 
                    {
                        WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.LongSword);
                    }
                    else
                    {
                        WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.ShortSword);
                       
                    }
                    break;
                }
                case HandGesture.Scissors:
                {
                    WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.ThrowObject);
                    break;
                }
            }
		}
        
        
    }
    

}
