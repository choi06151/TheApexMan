using System.Collections;
using UnityEngine;

public class ConsoleButton : MonoBehaviour
{
    public enum Type
    {
        LeftButton,
        RightButton,
        SelectButton,
    }
    
    
    private Vector3 _originalPosition;
    private Vector3 _pressedPosition;
    private bool _isMoving = false;
    private bool _isPressed = false;
    public float pressDistance = 0.01f;
    public float pressDuration = 0.6f;

    public Type myType;
    
    private Coroutine _moveCoroutine;
    private Coroutine _colorCoroutine;

    [Header("Material Settings")]
    public Renderer buttonRenderer; // 버튼의 Renderer (MeshRenderer)
    public Color defaultColor = Color.white;
    public Color pressedColor = Color.red;

    void Start()
    {
        _originalPosition = transform.localPosition;
        _pressedPosition = _originalPosition - new Vector3(0, pressDistance, 0);


        buttonRenderer=GetComponent<Renderer>();
        if (buttonRenderer != null)
        {
            buttonRenderer.material.SetColor("_BaseColor", defaultColor);
        }

        OnOffButton(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isPressed && other.CompareTag("PlayerFinger"))
        {
            DialogueText.Instance.PrintDebug("InputButton");
            ControlConsole.Instance.PushedButton(myType);
            StartCoroutine(PressButton());
        }
    }

    IEnumerator PressButton()
    {
        _isPressed = true;

        Vector3 targetPosition = _pressedPosition;

        // 위치 이동 및 색상 변경
        if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
        _moveCoroutine = StartCoroutine(MoveButton(targetPosition));

        if (_colorCoroutine != null) StopCoroutine(_colorCoroutine);
        _colorCoroutine = StartCoroutine(ChangeColor(pressedColor));

        // 눌려 있는 시간
        yield return new WaitForSeconds(pressDuration + 0.1f);

        // 복귀
        _moveCoroutine = StartCoroutine(MoveButton(_originalPosition));
        _colorCoroutine = StartCoroutine(ChangeColor(defaultColor));

        yield return new WaitForSeconds(pressDuration);

        _isPressed = false;
    }

    public void OnOffButton(bool isOn)
    {
        Vector3 targetPosition = isOn ? _originalPosition : _pressedPosition;
        Color targetColor = isOn ? defaultColor : pressedColor;

        if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
        _moveCoroutine = StartCoroutine(MoveButton(targetPosition));

        if (_colorCoroutine != null) StopCoroutine(_colorCoroutine);
        _colorCoroutine = StartCoroutine(ChangeColor(targetColor));

        // ✅ 렌더러 활성/비활성 처리
        if (buttonRenderer != null)
        {
            buttonRenderer.enabled = isOn;
        }
    }

    private IEnumerator MoveButton(Vector3 targetPosition)
    {
        _isMoving = true;

        Vector3 startPos = transform.localPosition;
        float elapsed = 0f;

        while (elapsed < pressDuration)
        {
            transform.localPosition = Vector3.Lerp(startPos, targetPosition, elapsed / pressDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = targetPosition;
        _isMoving = false;
    }

    private IEnumerator ChangeColor(Color targetColor)
    {
        if (buttonRenderer == null || buttonRenderer.material == null)
            yield break;

        Color startColor = buttonRenderer.material.GetColor("_BaseColor");
        float elapsed = 0f;

        while (elapsed < pressDuration)
        {
            Color newColor = Color.Lerp(startColor, targetColor, elapsed / pressDuration);
            buttonRenderer.material.SetColor("_BaseColor", newColor);
            elapsed += Time.deltaTime;
            yield return null;
        }

        buttonRenderer.material.SetColor("_BaseColor", targetColor);
    }
}
