using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HandStatusDetectScript : MonoBehaviour
{
    public static HandStatusDetectScript instance { get; private set; }
    
    public enum HandGesture
    {
        None,
        Fist,
        Scissors,
        Open
    }

    [SerializeField] public OVRSkeleton leftHandSkeleton;
    [SerializeField] public OVRHand leftHand;
    [SerializeField] public Transform leftHandWrist;

    private HandGesture _leftPreviousGesture = HandGesture.None;
    private HandGesture _leftCurrentGesture = HandGesture.None;

    private HandGesture _leftDetectedGesture = HandGesture.None;

    //손가락이 펴져있으면 false 접어져 있으면 true
    private bool _leftIndex = false;
    private bool _leftMiddle = false;
    private bool _leftRing = false;
    [SerializeField] public OVRSkeleton rightHandSkeleton;
    [SerializeField] public OVRHand rightHand;
    [SerializeField] public Transform rightHandWrist;

    private HandGesture _rightPreviousGesture = HandGesture.None;
    private HandGesture _rightCurrentGesture = HandGesture.None;
    private HandGesture _rightDetectedGesture = HandGesture.None;

    private bool _rightIndex = false;
    private bool _rightMiddle = false;
    private bool _rightRing = false;


    private float _leftGestureTimer = 0f;
    private float _rightGestureTimer = 0f;
    private float _distanceTimer = 0f;
    private const float _gestureHoldThreshold = 0.4f;
    private const float _longSwordThreshold = 1f;

    private Vector3 _rightPrevPos;
    private float _rightVelocity;
    private Vector3 _leftPrevPos;
    private float _leftVelocity;
    
    public float rightVelocity => _rightVelocity;
    public float leftVelocity => _leftVelocity;
    
    private bool _isMakeAble;



    public GameObject test;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
    
    }
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {

        
        
        
        
        
        
        if (!_isMakeAble) //제작 불가상태 
            return;

    
        
       
            Vector3 currentRightPos = rightHandWrist.position;
            _rightVelocity = (currentRightPos - _rightPrevPos).magnitude / Time.deltaTime;
            _rightPrevPos = currentRightPos;
            
            
            Vector3 currentLeftPos = leftHandWrist.position;
            _leftVelocity = (currentLeftPos - _leftPrevPos).magnitude / Time.deltaTime;
            _leftPrevPos = currentLeftPos;

          
            if (_leftVelocity < 0.1&&_leftVelocity!=0)
            {
            
                if (0.5 > leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Index) &&
                    IsIndexFingerTracked(leftHandSkeleton)) //접어진다면
                {
                    _leftIndex = true;
                }
                else
                {
                    _leftIndex = false;
                }

                if (0.3 > leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) &&
                    IsMiddleFingerTracked(leftHandSkeleton)) //접어진다면
                {
                    _leftMiddle = true;
                }
                else
                {
                    _leftMiddle = false;
                }

                if (0.0001 > leftHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring) &&
                    IsRingFingerTracked(leftHandSkeleton)) //접어진다면
                {
                    _leftRing = true;
                }
                else
                {
                    _leftRing = false;
                }

                if (_leftIndex && _leftMiddle && _leftRing) //전부 접었을때
                {
                    _leftDetectedGesture = HandGesture.Open;
                }
                else if (_leftIndex && _leftMiddle && !_leftRing) //가위 
                {
                    _leftDetectedGesture = HandGesture.Scissors;
                }
                else if (!_leftIndex && !_leftMiddle && !_leftRing) //보 
                {
                    _leftDetectedGesture = HandGesture.Fist;
                }
               
            }




        if (_rightVelocity < 0.1&&_rightVelocity!=0)
        {
       
            if (0.5 > rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Index) &&
                IsIndexFingerTracked(rightHandSkeleton)) //접어진다면
            {
                _rightIndex = true;
            }
            else
            {
                _rightIndex = false;
            }
        
            
            if (0.3 > rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) &&
                IsMiddleFingerTracked(rightHandSkeleton)) //접어진다면
            {
                _rightMiddle = true;
            }
            else
            {
                _rightMiddle = false;
            }

            if (0.0001 > rightHand.GetFingerPinchStrength(OVRHand.HandFinger.Ring) &&
                IsRingFingerTracked(rightHandSkeleton)) //접어진다면
            {
                _rightRing = true;
            }
            else
            {
                _rightRing = false;
            }
            
      
       


            if (_rightIndex && _rightMiddle && _rightRing) //보
            {
                _rightDetectedGesture = HandGesture.Open;
            }
            else if (_rightIndex && _rightMiddle && !_rightRing) //가위 
            {
                _rightDetectedGesture = HandGesture.Scissors;
            }
            else if (!_rightIndex && !_rightMiddle && !_rightRing) //주먹
            {
                _rightDetectedGesture = HandGesture.Fist;
            }

        }


    


        float distance = Vector3.Distance(leftHandWrist.position, rightHandWrist.position);
     
        if (_leftDetectedGesture == HandGesture.Fist && _rightDetectedGesture == HandGesture.Fist && distance <= 0.14f)
        {
            _distanceTimer += Time.deltaTime;

            if (_distanceTimer >= _longSwordThreshold &&
                !PlayerStatus.instance.CheckPlayerHasLongSword())
            {
                if (leftHandWrist.transform.position.y > rightHandWrist.transform.position.y) //주손결정
                {
                    WeaponControl.instance.EquipLongSword(true);
                }
                else
                {
                    WeaponControl.instance.EquipLongSword(false);
                }

                _distanceTimer = 0; // 재장착 방지용 초기화
            }
        }
        else
        {
            _distanceTimer = 0;
        }





        if (_leftPreviousGesture != _leftDetectedGesture) //만약 전 틱에 검사한 제스쳐랑 지금이랑 일치하지 않는다면
        {
            _leftPreviousGesture = _leftDetectedGesture; //최신화
            _leftGestureTimer = 0; //타이머도 최신화
        }
        else //일치한다면
        {
            if (_leftGestureTimer >= _gestureHoldThreshold) //임계값까지 gesture 인식타임을 증가시키고 일정치를 넘긴다면
            {
                if (_leftDetectedGesture != _leftCurrentGesture&& _rightVelocity <= 1f) //현재 인식값이 이전과 다른지 확인후 
                {
                    _leftCurrentGesture = _leftDetectedGesture; //다르다면 인식값을 초신화하고 

                    CheckCanModifyWeapon(true); //무기변경
                    return;
                }
            }
            else
            {
                _leftGestureTimer += Time.deltaTime;
            }
        }






        if (_rightPreviousGesture != _rightDetectedGesture) //만약 전 틱에 검사한 제스쳐랑 지금이랑 일치하지 않는다면
        {
            _rightPreviousGesture = _rightDetectedGesture; //최신화
            _rightGestureTimer = 0; //타이머도 최신화
        }
        else //일치한다면
        {
            if (_rightGestureTimer >= _gestureHoldThreshold) //임계값까지 gesture 인식타임을 증가시키고 일정치를 넘긴다면
            {
                if (_rightDetectedGesture != _rightCurrentGesture&& _rightVelocity <= 1f) //현재 인식값이 이전과 다른지 확인후 
                {
                    _rightCurrentGesture = _rightDetectedGesture; //다르다면 인식값을 초신화하고 

                    CheckCanModifyWeapon(false); //무기변경
                    return;
                }
            }
            else
            {
                _rightGestureTimer += Time.deltaTime;
            }
        }



   

    }

    public void CheckCanModifyWeapon(bool isLeftChange)
    {


        if (isLeftChange) //왼손 변화라면 왼손만 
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

                    WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.ShortSword);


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

               

                    
                    //WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.ShortSword);
                    test.GetComponent<WeaponCaller>().CallWeapon(WatchController.WatchType.RightWatch);
                    test.GetComponent<WeaponDamageTag>().InitSetting(20,WatchController.WatchType.RightWatch,PlayerStatus.WeaponType.ShortSword);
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


    bool IsFingerBoneTracked(OVRSkeleton skeleton, OVRSkeleton.BoneId boneId)
    {
        foreach (var bone in skeleton.Bones)
        {
            if (bone.Id == boneId)
                return bone.Transform != null;
        }

        return false; // 못 찾았거나 추적 안 됨
    }


    bool IsMiddleFingerTracked(OVRSkeleton skeleton)
    {
        return IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Middle1) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Middle2) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Middle3) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_MiddleTip);
    }

    bool IsRingFingerTracked(OVRSkeleton skeleton)
    {
        return IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Ring1) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Ring2) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Ring3) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_RingTip);
    }

    bool IsIndexFingerTracked(OVRSkeleton skeleton)
    {
        return IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Index1) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Index2) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Index3) &&
               IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_IndexTip);
    }


    public void SwitchIsMakeAble(bool input)
    {
        _isMakeAble=input;
    }


    public bool IsGrabHand(bool isLeft)
    {
        if (isLeft&&_leftCurrentGesture==HandGesture.Fist)
        {
            return true;
        }
        else if(!isLeft&&_rightCurrentGesture==HandGesture.Fist)
        {
            return true;
        }

        return false;
    }
}
