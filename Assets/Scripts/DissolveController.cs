using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DissolveController : MonoBehaviour
{
    
    [SerializeField] private Material dissolveMat;
    [SerializeField] private float _duration = 0.3f;
    public bool isFinised;
    private static readonly int DissolveID = Shader.PropertyToID("_Dissolve");
    
    // Start is called before the first frame update
    void Start()
    {
        
        


     
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void OffEffect(float wantDelay)
    {
        if (dissolveMat == null) return;
        StopAllCoroutines();
        isFinised = false;
        _duration = wantDelay;
        StartCoroutine(AnimateDissolve(0f, 1f,true));   // from 0 to 1
    }


    public void OnEffect(float wantDelay)
    {
        
        if (dissolveMat == null)
        {
            Renderer ren = GetComponent<Renderer>();

            if (ren == null)
            {
                // 자식 중에서 Renderer 찾아오기
                ren = GetComponentInChildren<Renderer>();
            }

            if (ren != null)
            {
                dissolveMat = ren.material; // material은 인스턴스 복제
            }
        }

        isFinised = false;
        StopAllCoroutines();
        _duration = wantDelay;
        
        StartCoroutine(AnimateDissolve(1f, 0f,false));   // from 1 to 0
    }

    

    private IEnumerator AnimateDissolve(float from, float to,bool isDestroy)
    {
        float elapsed = 0f;
        dissolveMat.SetFloat(DissolveID, from);

        while (elapsed < _duration)
        {
            elapsed += Time.deltaTime;
            float v = Mathf.Lerp(from, to, elapsed / _duration);   // 0~1 보간
            dissolveMat.SetFloat(DissolveID, v);
            yield return null;
        }

        dissolveMat.SetFloat(DissolveID, to); // 최종 값 스냅
        isFinised = true;
        if (isDestroy)
            Destroy(gameObject);
    }
    
}