using System.Collections;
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

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            Vector3 newScale = Vector3.Lerp(initialScale, targetScale, t);
            this.transform.localScale = newScale;
            yield return null;
        }

        CheckIsParing();
        this.transform.localScale = targetScale;
    }

    private void CheckIsParing()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        // 월드 공간에서의 중심과 크기 계산
        Vector3 center = box.transform.TransformPoint(box.center);
        Vector3 halfExtents = Vector3.Scale(box.size * 0.5f, box.transform.lossyScale);
        Quaternion orientation = box.transform.rotation;

        // OverlapBox로 주변 충돌체 검사
        Collider[] hits = Physics.OverlapBox(center, halfExtents, orientation);
        
        foreach (Collider hit in hits)
        {
            //if (hit.CompareTag("PlayerWeapon"))
            //{
            //    Debug.Log("🎯 패링 성공! " + hit.name);
            //    // 필요하다면 이벤트나 연출 추가 가능
            //    //caller.getcomponent 
            //    return;
            //}
            //else if(hit.CompareTag("Player"))
            //{
            //    Debug.Log("🎯 패링 실패 데미지 얻음! " + hit.name);
            //    return;
            //}
        }
    }
}