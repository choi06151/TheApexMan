using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarningMaker : MonoBehaviour
{
    
    public RectTransform alertIcon; // Image의 RectTransform
    public Canvas warningCanvas;
    
    private GameObject _noticeTarget;
    private bool _isWarningOn;

    private float canvaswidth;
    
    public static WarningMaker Instance { get; private set; }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

            // 적 Transform

            
            private void Awake()
            {
                // 싱글턴 초기화
                if (Instance != null && Instance != this)
                {
                    Destroy(gameObject);
                    return;
                }
                Instance = this;
                DontDestroyOnLoad(gameObject);  // 씬 전환에도 유지되게 할 경우
            }
            
            void Update()
            {
                if (_isWarningOn && _noticeTarget != null)
                {
                    Transform cam = Camera.main.transform;
                    Vector3 toEnemy = (_noticeTarget.transform.position - cam.position).normalized;

                    float dotForward = Vector3.Dot(cam.forward, toEnemy);
                    if (dotForward > 0.7f)
                    {
                        warningCanvas.gameObject.SetActive(false);
                        _isWarningOn = false;
                        _noticeTarget = null;
                        return;
                    }

                    // 👇 월드 기준 → 카메라의 로컬 좌표계로 변환
                    Vector3 localDir = cam.InverseTransformDirection(toEnemy).normalized;

                    float xVal = Mathf.Clamp(localDir.x, -1f, 1f);
                    float yVal = Mathf.Clamp(localDir.y, -1f, 1f);

                    float xPos = xVal * 0.15f;  // anchoredPosition x = -0.15 ~ 0.15
                    float yPos = yVal * 0.1f;   // anchoredPosition y = -0.1 ~ 0.1

                    alertIcon.anchoredPosition = new Vector2(xPos, yPos);
                }

            }



    public void NotifyWarning(GameObject noticeTarget)
    {
        _noticeTarget=noticeTarget;
        _isWarningOn = true;
        warningCanvas.gameObject.SetActive(true);
    }
       

}
