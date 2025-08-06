using UnityEngine;
using DG.Tweening; // DOTween 추가

public class ConsoleButton : MonoBehaviour
{
    public int buttonIdx;
    private Vector3 _originalPosition;
    private Vector3 _pressedPosition;

    private bool _isPressed = false;
    private bool _isJustButtonMode;
    private BoxCollider _buttonCollider;

    public float pressDistance = 0.01f;
    public float pressDuration = 0.6f;

    [Header("Material Settings")]
    public Renderer buttonRenderer;
    public Color defaultColor = Color.white;
    public Color pressedColor = Color.red;

    private Tween _moveTween;
    private Tween _colorTween;

    
    
    void Start()
    {
        _originalPosition = transform.localPosition;
        _pressedPosition = _originalPosition - new Vector3(0, pressDistance, 0);

        _buttonCollider = GetComponent<BoxCollider>();
        buttonRenderer = GetComponent<Renderer>();

        if (buttonRenderer != null)
            buttonRenderer.material.SetColor("_BaseColor", defaultColor);

        OnOffButton(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isPressed || !other.CompareTag("PlayerFinger"))
            return;
        SoundManager.Instance.PlaySound(DynamicButtonController.Instance.pushButtonSfx);
        DynamicButtonController.Instance.AllButtonsOnCoolTime();
        
        
        var group = DynamicButtonController.Instance.GetLinkedGroup(buttonIdx);
        if (group != null)
        {
            foreach (int idx in group)
            {
                var partner = DynamicButtonController.Instance.GetButtonByIdx(idx);
                if (partner != null && !partner._isPressed)
                {
                    DynamicButtonController.Instance.PressedButton(idx);

                    if (partner._isJustButtonMode)
                        partner.QuickPressEffect();
                    else
                        partner.PressButton();
                }
            }
        }
        else
        {
            DynamicButtonController.Instance.PressedButton(buttonIdx);

            if (_isJustButtonMode)
                QuickPressEffect();
            else
                PressButton();
        }
    }

    public void QuickPressEffect()
    {
        if (_isPressed) return;
        _isPressed = true;
        _buttonCollider.enabled = false;

        Debug.Log("quick press");

        // DOTween 시퀀스
        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOLocalMove(_pressedPosition, 0.1f))
           .Join(buttonRenderer.material.DOColor(pressedColor, "_BaseColor", 0.1f))
           .AppendInterval(0.1f)
           .Append(transform.DOLocalMove(_originalPosition, 0.1f))
           .Join(buttonRenderer.material.DOColor(defaultColor, "_BaseColor", 0.1f))
           .OnComplete(() =>
           {
               _isPressed = false;
               _buttonCollider.enabled = true;
           });
    }

    public void PressButton()
    {
        if (_isPressed) return;
        _isPressed = true;
        _buttonCollider.enabled = false;

        Debug.Log("press");

        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOLocalMove(_pressedPosition, pressDuration))
           .Join(buttonRenderer.material.DOColor(pressedColor, "_BaseColor", pressDuration))
           .AppendInterval(0.1f)
           .Append(transform.DOLocalMove(_originalPosition, pressDuration))
           .Join(buttonRenderer.material.DOColor(defaultColor, "_BaseColor", pressDuration))
           .OnComplete(() =>
           {
               _isPressed = false;
               _buttonCollider.enabled = true;
           });
    }

    public void SetButton(bool type)
    {
        _isJustButtonMode = type;
        OnOffButton(true);
    }

    public void OnOffButton(bool isOn)
    {


        _buttonCollider.enabled = isOn;
        buttonRenderer.enabled = isOn;

        Vector3 targetPosition = isOn ? _originalPosition : _pressedPosition;
        Color targetColor = isOn ? defaultColor : pressedColor;

        // 기존 Tween 제거 후 새로 실행
        _moveTween?.Kill();
        _colorTween?.Kill();

        _moveTween = transform.DOLocalMove(targetPosition, pressDuration);
        _colorTween = buttonRenderer.material.DOColor(targetColor, "_BaseColor", pressDuration);
    }

    public void MakeCoolTime()
    {
        GetComponent<Collider>().enabled = false;
        
        DOVirtual.DelayedCall(0.5f, () =>
        {
            GetComponent<Collider>().enabled = true;
        });
    }
}
