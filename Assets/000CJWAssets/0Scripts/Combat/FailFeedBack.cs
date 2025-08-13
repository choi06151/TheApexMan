using System;
using System.Collections;
using UnityEngine;

public class FailFeedBack : MonoBehaviour
{
    private void Start()
    {
        transform.localScale = Vector3.zero;
        StartCoroutine(GrowAndDestroy());
    }

    private IEnumerator GrowAndDestroy()
    {
        float duration = 1f;
        float elapsed = 0f;
        Vector3 targetScale = Vector3.one * 50f;

        while (elapsed < duration)
        {
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = targetScale;

        yield return new WaitForSeconds(1f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            var stunable = other.GetComponentInChildren<IStunable>();
            if (stunable != null)
            {
                stunable.ParingSuccessed();
            }
        }
    }
}