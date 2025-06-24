using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsoleButton : MonoBehaviour
{
    private Vector3 _originalPosition;
    private bool _isPressed = false;
    public float pressDistance = 0.5f;
    public float pressDuration = 0.2f;

    void Start()
    {
        _originalPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isPressed && other.CompareTag("PlayerFinger"))
        {
            StartCoroutine(PressButton());
        }
    }

    IEnumerator PressButton()
    {
        _isPressed = true;

        Vector3 targetPosition = _originalPosition - new Vector3(0, pressDistance, 0);

        // 아래로 이동
        float elapsed = 0f;
        while (elapsed < pressDuration)
        {
            transform.position = Vector3.Lerp(_originalPosition, targetPosition, elapsed / pressDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;

        // 살짝 대기 (선택 사항)
        yield return new WaitForSeconds(0.1f);

        // 원래 위치로 복귀
        elapsed = 0f;
        while (elapsed < pressDuration)
        {
            transform.position = Vector3.Lerp(targetPosition, _originalPosition, elapsed / pressDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = _originalPosition;

        _isPressed = false;
    }
}