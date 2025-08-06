using System;
using System.Collections;
using UnityEngine;

public class Burst : MonoBehaviour
{
    
    public AudioClip burstStartSfx;
    
    
    private void Start()
    {
        transform.localScale = Vector3.zero;
        SoundManager.Instance.PlaySound(burstStartSfx);
        StartCoroutine(GrowAndDestroy());
    }

    private IEnumerator GrowAndDestroy()
    {
        float duration = 1f;
        float elapsed = 0f;
        Vector3 targetScale = Vector3.one * 1000f;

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
            
            Destroy(other.gameObject);
        }
    }
}