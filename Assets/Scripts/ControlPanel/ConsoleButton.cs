using System.Collections;
using UnityEngine;

public class ConsoleButton : MonoBehaviour
{
 
    
    public int buttonIdx;
    private Vector3 _originalPosition;
    private Vector3 _pressedPosition;
    private bool _isMoving = false;
    private bool _isPressed = false;
    private bool _isJustButtonMode;
    private BoxCollider _buttonCollider;
    public float pressDistance = 0.01f;
    public float pressDuration = 0.6f;
    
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

        _buttonCollider = GetComponent<BoxCollider>();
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
            

            var group = DynamicButtonController.Instance.GetLinkedGroup(buttonIdx);
            if (group != null)
            {
                foreach (int idx in group)
                {
                    var partner = DynamicButtonController.Instance.GetButtonByIdx(idx);
                    if (partner != null && !partner._isPressed)
                    {
                        DynamicButtonController.Instance.PressedButton(idx); // 필요시 호출
                        if (partner._isJustButtonMode)
                            partner.StartCoroutine(partner.QuickPressEffect());
                        else
                            partner.StartCoroutine(partner.PressButton());
                    }
                }
            }
            else
            {
                DynamicButtonController.Instance.PressedButton(buttonIdx);

                if (_isJustButtonMode)
                    StartCoroutine(QuickPressEffect());
                else
                    StartCoroutine(PressButton());
            }
        }
    }

    IEnumerator QuickPressEffect()
    {
        // 눌림 off
        if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
        _moveCoroutine = StartCoroutine(MoveButton(_pressedPosition));

        if (_colorCoroutine != null) StopCoroutine(_colorCoroutine);
        _colorCoroutine = StartCoroutine(ChangeColor(pressedColor));

        yield return new WaitForSeconds(0.1f); // 매우 짧은 눌림 효과

        // 복귀 on
        _moveCoroutine = StartCoroutine(MoveButton(_originalPosition));
        _colorCoroutine = StartCoroutine(ChangeColor(defaultColor));
    }

    IEnumerator PressButton()
    {
        _isPressed = true;

       

        // 위치 이동 및 색상 변경 // off
        if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
        _moveCoroutine = StartCoroutine(MoveButton(_pressedPosition));

        if (_colorCoroutine != null) StopCoroutine(_colorCoroutine);
        _colorCoroutine = StartCoroutine(ChangeColor(pressedColor));

        // 눌려 있는 시간
        yield return new WaitForSeconds(pressDuration + 0.1f);

        // 복귀 on
        _moveCoroutine = StartCoroutine(MoveButton(_originalPosition));
        _colorCoroutine = StartCoroutine(ChangeColor(defaultColor));

        yield return new WaitForSeconds(pressDuration);

        _isPressed = false;
    }

    public void SetButton(bool type)
    {
        _isJustButtonMode = type;
        OnOffButton(true);
    }
    
    
    
    public void OnOffButton(bool isOn)
    {
        buttonRenderer.enabled = isOn;
        Vector3 targetPosition = isOn ? _originalPosition : _pressedPosition;
        Color targetColor = isOn ? defaultColor : pressedColor;

        if (_moveCoroutine != null) StopCoroutine(_moveCoroutine);
        _moveCoroutine = StartCoroutine(MoveButton(targetPosition));

        if (_colorCoroutine != null) StopCoroutine(_colorCoroutine);
        _colorCoroutine = StartCoroutine(ChangeColor(targetColor)); 
        
    }
    //눌리자마자 콜리더는 꺼져야함
    //전체가 다 눌렸으면 meshrenderer는 꺼져야고
    //올라오기 시작하자마자 meshrender는 켜져야하고
    //다 올라오면 콜리더는 켜져야함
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
