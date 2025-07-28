using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E3Bullet : MonoBehaviour
{
    private Coroutine _scalingCoroutine;

    public void ShrinkOverTime(float duration)
    {
        if (_scalingCoroutine != null)
        {
            StopCoroutine(_scalingCoroutine);
        }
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

        this.transform.localScale = targetScale;
        Destroy(this.gameObject);
    }
}
