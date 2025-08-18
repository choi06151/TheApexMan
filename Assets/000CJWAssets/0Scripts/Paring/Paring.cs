using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Paring : MonoBehaviour
{
    private Coroutine _scalingCoroutine;
    private GameObject _caller;

    public void ShrinkOverTime(float duration, GameObject caller)
    {
        if (_scalingCoroutine != null)
        {
            StopCoroutine(_scalingCoroutine);
        }
       
        _caller=caller;
        
        _scalingCoroutine = StartCoroutine(ShrinkCoroutine(duration));
    }

    private IEnumerator ShrinkCoroutine(float duration)
    {
        Vector3 initialScale = this.transform.localScale;
        Vector3 targetScale = new Vector3(0f, initialScale.y, 0f);

        bool isSlowStart = false; 
        
        
        
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (elapsed >= duration / 7*6&&!isSlowStart)// 패링 중간에 슬슬 공격할때 
            {
                isSlowStart = true;
                Time.timeScale = 0.05f; //0.05
                Time.fixedDeltaTime = 0.02f * Time.timeScale; // physics 업데이트도 맞춰줌

                yield return new WaitForSecondsRealtime(0.7f); // 실제 시간 기준으로 2초간 대기 0.7

                // ⏱ 불렛타임 해제
                Time.timeScale = 1f;
                Time.fixedDeltaTime = 0.02f;
            }
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            Vector3 newScale = Vector3.Lerp(initialScale, targetScale, t);
            this.transform.localScale = newScale;
            yield return null;
        }

        
  
        this.transform.localScale = targetScale;
        GetComponent<BulletDetecter>()?.IsKnifeIn();

        GetComponent<Poolable>().ReturnToPool();
        //Destroy(this.gameObject);
    }
    
    
}