using System;
using System.Collections;
using UnityEngine;

public class Expand : MonoBehaviour
{
    public AudioClip expandSfx;
    private void Start()
    {
        transform.localScale = Vector3.zero;
        SoundManager.Instance.PlaySound(expandSfx);
        StartCoroutine(GrowAndDestroy());
    }

    private IEnumerator GrowAndDestroy()
    {
        float duration = 1f;
        float elapsed = 0f;
        Vector3 targetScale = Vector3.one * 500f;

        while (elapsed < duration)
        {
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localScale = targetScale;

    
    
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            
            Destroy(other.gameObject);
        }
    }
}