using System;
using System.Collections;
using UnityEngine;

public class AssistAIController : MonoBehaviour
{
    public static AssistAIController Instance { get; private set; }

    private Transform _playerCamera;    // 카메라 기준 (정면용)
    [SerializeField] private Transform _playerRig;   // 플레이어 기준 오브젝트 (오른쪽용)

    private float _moveSpeed = 1f;
    private float _distanceForward = 0.4f;
    private float _distanceRight = 0.3f;
    private bool _wasMoving = false;
    
    
    private bool _isMovingToFront = true;
    private Vector3 _targetPosition;
    public DialogueData Test;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        _playerCamera = Camera.main.transform;

        if (_playerRig == null)
        {
            Debug.LogWarning("Player Rig (기준 오브젝트)가 지정되지 않았습니다.");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            _isMovingToFront = !_isMovingToFront;

            if (_isMovingToFront)
                Debug.Log("AI가 앞으로 이동합니다.");
            else
                Debug.Log("AI가 오른쪽으로 돌아갑니다.");
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            DialogueText.Instance.ShowDialogue(Test);

        }
        
        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            DialogueText.Instance.PrintDebug("Destory the wall");
            FindWallAndBroker.Instance.BreakWall();

        }
    }

    private void LateUpdate()
    {
        if (_playerCamera == null)
            _playerCamera = Camera.main.transform;

        Vector3 targetPos = _isMovingToFront ? GetFrontPosition() : GetRightSidePosition();

        // 이동
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * _moveSpeed);

        // 이동 방향
        Vector3 moveDirection = targetPos - transform.position;
        

        // ✅ 거리 체크해서 도착 여부 판단
        float remainingDistance = Vector3.Distance(transform.position, targetPos);
        bool isMoving = remainingDistance > 0.2f;

        // 상태 변화 체크
        if (isMoving && !_wasMoving)
        {
            // 이동 시작
            AppereanceController.Instance.ChangeToMovingMode();
        }
        else if (!isMoving && _wasMoving)
        {
            // 이동 끝
            AppereanceController.Instance.ChangeToDefaultMode();
        }

        _wasMoving = isMoving; // 상태 업데이트
    }

    private Vector3 GetRightSidePosition()
    {
        if (_playerRig == null) return transform.position;

        // 카메라 회전 영향을 줄이기 위해 y축 기준으로만 고정
        Vector3 right = _playerRig.right.normalized;
        Vector3 basePosition = _playerRig.position;
        basePosition.y = transform.position.y; // AI가 y축 흔들리지 않게 고정

        return basePosition + right * _distanceRight;
    }

    private Vector3 GetFrontPosition()
    {
        return _playerCamera.position + _playerCamera.forward * _distanceForward;
    }

    public void MoveToFront()
    {
        _isMovingToFront = true;
    }

    public void ReturnToRight()
    {
        _isMovingToFront = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        
    }
}
