using DG.Tweening;
using UnityEngine;

public class Boss2Attack : MonoBehaviour
{
    [Header("Speed Settings")]
    private float speedThreshold = 200f; // 속도 기준
    private Vector3 _lastPosition;
    private float _currentSpeed;

    [Header("SphereCast Settings")]
    public float sphereRadius = 0.3f; // 구체 반지름
    public LayerMask hitLayers;       // 체크할 레이어

    [Header("Debug Settings")]
    public bool drawRuntimeSpheres = true; // 인게임에서도 구체 시각화
    public int sphereSteps = 20;           // 구체 샘플링 개수
    public float sphereLifetime = 0.2f;    // 구체 유지 시간 (초)
    public Material debugMaterial;         // 디버그용 머티리얼 (선택)
    public float xOffset = 0f;          // 이동 방향 기준 왼쪽으로 이동 거리

    public GameObject paringSuccessVfx;
    public AudioClip paringSuccessSfx;
    public PlayerParingDetecter playerParingDetecter;

    private bool _isDetectStart;
    void Start()
    {
        
        DOVirtual.DelayedCall(1f, () =>
        {
            _isDetectStart = true;
            _lastPosition = transform.position;
        
        });
    }

    void Update()
    {
        if (_isDetectStart)
        {
            // 프레임 간 위치 변화량 / 시간 = 속도
            Vector3 movement = transform.position - _lastPosition;
            _currentSpeed = movement.magnitude / Time.deltaTime;

            Debug.Log(_currentSpeed + " 속도");

            if (_currentSpeed >= speedThreshold)
            {
                OnHighSpeed(movement);
            }

            _lastPosition = transform.position;
        }
       
    }

    void OnHighSpeed(Vector3 movement)
    {
        
            // Y값 고정 (예: 무기 높이에 맞추기)
            float fixedY = _lastPosition.y+0.2f ;

            // 이동 경로 (Y 고정)
            Vector3 startBase = new Vector3(_lastPosition.x, fixedY, _lastPosition.z);
            Vector3 endBase   = new Vector3(transform.position.x, fixedY, transform.position.z);

            Vector3 movementFixed = endBase - startBase;
            float distance = movementFixed.magnitude;
            Vector3 direction = movementFixed.normalized;

            // ✅ 이동 방향 기준 왼쪽 벡터 구하기
            Vector3 leftOffset = Vector3.Cross(Vector3.up, direction) * xOffset;

            // ✅ 최종 오프셋 적용된 경로
            Vector3 start = startBase + leftOffset;
            Vector3 end   = endBase + leftOffset;

            bool isPlayerDefense = false;
            // SphereCastAll
            RaycastHit[] hits = Physics.SphereCastAll(start, sphereRadius, direction, distance);
            foreach (var hit in hits)
            {
                if (hit.collider.CompareTag("PlayerWeapon"))
                {
                    isPlayerDefense = true;
                
                    GameObject vfx =Instantiate(paringSuccessVfx, hit.point, Quaternion.identity);
                    Destroy(vfx,1.5f);
                    SoundManager.Instance.PlaySound(paringSuccessSfx);
               
                    
                    playerParingDetecter.Damageable.GetDamaged(40f);
                    PlayerStatus.instance.damageController.CalculateDamage(-40, PlayerStatus.WeaponType.LongSword,
                        WatchController.WatchType.LeftWatch, gameObject);
                
                    break; // 무기에 닿으면 바로 종료
                }
                
            }

            if (!isPlayerDefense)
            {
                PlayerStatus.instance.damageController.CalculateGetDamage(10); //플레이어한테 데미지 주기
            }
            
            // 디버그 시각화
            Debug.DrawLine(start, end, Color.red, 1f); 
            if (drawRuntimeSpheres) DrawRuntimeWireSpheres(start, end);
     

        
    }

    /// <summary>
    /// 인게임에서도 보이는 WireSphere 경로를 그리는 함수
    /// </summary>
    void DrawRuntimeWireSpheres(Vector3 start, Vector3 end)
    {
        for (int i = 0; i <= sphereSteps; i++)
        {
            Vector3 pos = Vector3.Lerp(start, end, i / (float)sphereSteps);
            DrawSphere(pos, sphereRadius, Color.red, sphereLifetime);
        }
    }

    /// <summary>
    /// 런타임에서 보이는 구체 생성
    /// </summary>
    void DrawSphere(Vector3 position, float radius, Color color, float duration)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = position;
        sphere.transform.localScale = Vector3.one * radius * 2f;

        // 충돌 방지용 Collider 제거
        Destroy(sphere.GetComponent<Collider>());

        // 디버그 머티리얼 적용 (선택)
        if (debugMaterial != null)
        {
            sphere.GetComponent<MeshRenderer>().material = debugMaterial;
        }
        else
        {
            sphere.GetComponent<MeshRenderer>().material.color = color;
        }

        // 일정 시간 후 제거
        Destroy(sphere, duration);
    }
}
