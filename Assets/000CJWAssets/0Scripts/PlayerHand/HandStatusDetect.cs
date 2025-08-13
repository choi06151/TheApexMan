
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

    [SerializeField] public OVRSkeleton rightHandSkeleton;
    [SerializeField] public OVRHand rightHand;
    [SerializeField] public Transform rightHandWrist;

    private HandGesture _leftPreviousGesture = HandGesture.None;
    private HandGesture _leftCurrentGesture = HandGesture.None;
    private HandGesture _leftDetectedGesture = HandGesture.None;

    private HandGesture _rightPreviousGesture = HandGesture.None;
    private HandGesture _rightCurrentGesture = HandGesture.None;
    private HandGesture _rightDetectedGesture = HandGesture.None;

    private bool _leftIndex = false;
    private bool _leftMiddle = false;
    private bool _leftRing = false;

    private bool _rightIndex = false;
    private bool _rightMiddle = false;
    private bool _rightRing = false;

    private float _leftGestureTimer = 0f;
    private float _rightGestureTimer = 0f;
    private float _distanceTimer = 0f;
    private const float _gestureHoldThreshold = 0.2f;
    private const float _longSwordThreshold = 1f;

    private bool _currentLongHand;
    
    
    private Vector3 _rightPrevPos;
    private float _rightVelocity;
    private Vector3 _leftPrevPos;
    private float _leftVelocity;

    public float rightVelocity => _rightVelocity;
    public float leftVelocity => _leftVelocity;

    private bool _isMakeAble;

    // ✅ 제스처 계산 주기(타임슬로우 무시)
    private float _gestureCheckInterval = 0.02f;
    private float _gestureCheckTimer = 0f;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    private void Update()
    {   
        
      
        if (!_isMakeAble) return;
      
        // ✅ 슬로우 모션 무시: 실제 시간 기준으로만 계산
        _gestureCheckTimer += Time.unscaledDeltaTime;
        if (_gestureCheckTimer < _gestureCheckInterval) return;
        _gestureCheckTimer = 0f;

        // --- 손 이동 속도 계산 ---
        Vector3 currentRightPos = rightHandWrist.position;
        _rightVelocity = (currentRightPos - _rightPrevPos).magnitude / Time.unscaledDeltaTime;
        _rightPrevPos = currentRightPos;

        Vector3 currentLeftPos = leftHandWrist.position;
        _leftVelocity = (currentLeftPos - _leftPrevPos).magnitude / Time.unscaledDeltaTime;
        _leftPrevPos = currentLeftPos;

        // --- 제스처 감지 ---
        DetectGesture(ref _leftDetectedGesture, leftHand, leftHandSkeleton, _leftVelocity,
                      ref _leftIndex, ref _leftMiddle, ref _leftRing);
        DetectGesture(ref _rightDetectedGesture, rightHand, rightHandSkeleton, _rightVelocity,
                      ref _rightIndex, ref _rightMiddle, ref _rightRing);

        // --- 양손 주먹 근접 시 롱소드 생성 ---
        float distance = Vector3.Distance(leftHandWrist.position, rightHandWrist.position);
        if (_leftDetectedGesture == HandGesture.Fist && _rightDetectedGesture == HandGesture.Fist && distance <= 0.14f)
        {
            _distanceTimer += Time.unscaledDeltaTime;

            if (_distanceTimer >= _longSwordThreshold &&
                !PlayerStatus.instance.CheckPlayerHasLongSword())
            {
                if (leftHandWrist.transform.position.y > rightHandWrist.transform.position.y) 
                    {
                        _currentLongHand=true;
                         WeaponControl.instance.EquipLongSword(true);
                    }
                else
                    {
                        _currentLongHand=false;
                        WeaponControl.instance.EquipLongSword(false);
                    }
                _distanceTimer = 0;
            }
        }
        else
        {
            _distanceTimer = 0;
        }

        // --- 왼손 제스처 타이머 ---
        if (_leftPreviousGesture != _leftDetectedGesture)
        {
            _leftPreviousGesture = _leftDetectedGesture;
            _leftGestureTimer = 0;
        }
        else
        {
            _leftGestureTimer += Time.unscaledDeltaTime;
            if (_leftGestureTimer >= _gestureHoldThreshold)
            {
                if (_leftDetectedGesture != _leftCurrentGesture && _rightVelocity <= 1f)
                {
                    _leftCurrentGesture = _leftDetectedGesture;
                    CheckCanModifyWeapon(true);
                    return;
                }
            }
        }

        // --- 오른손 제스처 타이머 ---
        if (_rightPreviousGesture != _rightDetectedGesture)
        {
            _rightPreviousGesture = _rightDetectedGesture;
            _rightGestureTimer = 0;
        }
        else
        {
            _rightGestureTimer += Time.unscaledDeltaTime;
            if (_rightGestureTimer >= _gestureHoldThreshold)
            {
                if (_rightDetectedGesture != _rightCurrentGesture && _rightVelocity <= 1f)
                {
                    _rightCurrentGesture = _rightDetectedGesture;
                    CheckCanModifyWeapon(false);
                    return;
                }
            }
        }
    }

    private void DetectGesture(ref HandGesture detectedGesture, OVRHand hand, OVRSkeleton skeleton, float velocity,
                               ref bool index, ref bool middle, ref bool ring)
    {
        if (velocity >= 0.1f || velocity == 0f) return;

        index = hand.GetFingerPinchStrength(OVRHand.HandFinger.Index) < 0.5f &&
                IsIndexFingerTracked(skeleton);
        
        middle = hand.GetFingerPinchStrength(OVRHand.HandFinger.Middle) < 0.3f &&
                 IsMiddleFingerTracked(skeleton);

        ring = hand.GetFingerPinchStrength(OVRHand.HandFinger.Ring) < 0.0001f &&
               IsRingFingerTracked(skeleton);

        // 🔹 안정화: Index=true는 접음
        if (index && middle && ring) detectedGesture = HandGesture.Open;      // 보
        else if (index && middle && !ring) detectedGesture = HandGesture.Scissors; // 가위
        else if (!index && !middle && !ring) detectedGesture = HandGesture.Fist;   // 주먹
    }

    public void CheckCanModifyWeapon(bool isLeftChange)
    {
        
        bool hasLong = PlayerStatus.instance.CheckPlayerHasLongSword();
        bool targetIsLeft = hasLong ? _currentLongHand : isLeftChange;
        
        if (!hasLong && targetIsLeft)
        {
            switch (_leftCurrentGesture)
            {
                case HandGesture.Open:      WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.None); break;
                case HandGesture.Fist:      WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.ShortSword); break;
                case HandGesture.Scissors:  WeaponControl.instance.CreateWeapon(true, PlayerStatus.WeaponType.ThrowObject); break;
            }
        }
        else
        {
            switch (_rightCurrentGesture)
            {
                case HandGesture.Open:      WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.None); break;
                case HandGesture.Fist:      WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.ShortSword); break;
                case HandGesture.Scissors:  WeaponControl.instance.CreateWeapon(false, PlayerStatus.WeaponType.ThrowObject); break;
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
        return false;
        
    }

    bool IsMiddleFingerTracked(OVRSkeleton skeleton) =>
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Middle1) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Middle2) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Middle3) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_MiddleTip);

    bool IsRingFingerTracked(OVRSkeleton skeleton) =>
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Ring1) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Ring2) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Ring3) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_RingTip);

    bool IsIndexFingerTracked(OVRSkeleton skeleton) =>
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Index1) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Index2) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_Index3) &&
        IsFingerBoneTracked(skeleton, OVRSkeleton.BoneId.Hand_IndexTip);

    public void SwitchIsMakeAble(bool input)
    {
        _isMakeAble = input;
        Debug.Log($"[HandStatusDetect] SwitchIsMakeAble({input}) on {GetInstanceID()} (time={Time.time})");
    }

    public bool IsGrabHand(bool isLeft)
    {
        if (isLeft && _leftCurrentGesture == HandGesture.Fist) return true;
        if (!isLeft && _rightCurrentGesture == HandGesture.Fist) return true;
        return false;
    }
}
