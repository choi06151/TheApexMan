using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class ChipAppeareance : MonoBehaviour
{
    [Header("Material 후보 리스트")]
    [SerializeField] private List<Material> materialOptions;

    private Renderer _renderer;

    private Coroutine _outlineCoroutine;
    private Coroutine _fadeCoroutine;
    private bool? _currentFadeInState = null;
    private bool _isAbsorbing;
    private GameObject absorbingTarget;
    private float _rotateSpeed = 0;
    private Vector3 _direction = Vector3.up;
    private Vector3 originalLocalPosition;
    private Vector3 originalLocalScale;
    private Coroutine _restoreCoroutine;
    private Coroutine _completeAbsorbCoroutine;
    [Header("디스플레이 요소")]
    public DisplayWeapon displayWeapon;
    public GameObject displayVFX;
    public GameObject display;
    public GameObject touchRange;

    public enum ChipMode
    {
        Default,
        UI,
        Grab,
        Absorb
    }

    private ChipMode _currentMode = ChipMode.Default;
    private Coroutine _rotateCoroutine;

    
    private void Start()
    {
        _renderer = GetComponent<Renderer>();
        ChangeToDefaultMode();

        originalLocalPosition = transform.localPosition;
        originalLocalScale = transform.localScale;

        if (_renderer == null)
            Debug.LogWarning("Renderer를 찾을 수 없습니다.");
    }


    private void Update()
    {
        if (_rotateSpeed > 0f && _direction != Vector3.zero)
        {
            transform.Rotate(_direction * _rotateSpeed * Time.deltaTime);
        }

        if (_isAbsorbing && absorbingTarget != null)
        {
            Vector3 targetLocalPos = transform.parent.InverseTransformPoint(absorbingTarget.transform.position);
            Vector3 targetScale = originalLocalScale * 0.4f;

            transform.localPosition = Vector3.Lerp(originalLocalPosition, targetLocalPos, 0.5f);
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * 5f);
        }
    }


    public void ChangeToDefaultMode()
    {
        if (_currentMode == ChipMode.Default)
            return;

        StopAllModeCoroutines();
        _currentMode = ChipMode.Default;

        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[0];
            AdjustOutlineColor(movingMat);
        }

        displayWeapon.enabled = true;
        _rotateSpeed = 100f;
        _direction = Random.onUnitSphere;
        StartFadeTouchRange(false);
    }

    public void ChangeToGrabedMode() // 잡았을 때
    {
        WatchController.Instance.SetCanOnHandStatusAll(false);
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[1];
            AdjustOutlineColor(movingMat);
           
            if (_isAbsorbing == true)
            {
                _isAbsorbing = false;
                absorbingTarget = null;
            
            }
            _rotateSpeed = 20f;
             _direction = Random.onUnitSphere;
            
            
            StartFadeTouchRange(false);
        }
    }

    public void ChangeToUIMode()
    {
        if (_currentMode == ChipMode.UI)
            return;
        WatchController.Instance.SetCanOnHandStatusAll(true);
        StopAllModeCoroutines();
        _currentMode = ChipMode.UI;

        if (_renderer != null && materialOptions.Count > 2)
        {
            Material movingMat = materialOptions[2];
            AdjustOutlineColor(movingMat);
        }

        _isAbsorbing = false;
        absorbingTarget = null;

        displayWeapon.enabled = false;

        _rotateCoroutine = StartCoroutine(RotateToIdentityThenStartYRotation());
    }

    public void ReturnBackOriginPosition()
    {
        WatchController.Instance.SetCanOnHandStatusAll(true);
        if (_restoreCoroutine != null)
            StopCoroutine(_restoreCoroutine);
        _restoreCoroutine = StartCoroutine(RestoreOriginalTransform());
    }
    public void ChangeToAbsorbMode(GameObject absorbTarget)
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[3];
            AdjustOutlineColor(movingMat);
        }

        _isAbsorbing = true;
        absorbingTarget = absorbTarget;

        _rotateSpeed = 0f;
        _direction = Vector3.zero;

        // 복원 중이었다면 중단
        if (_restoreCoroutine != null)
            StopCoroutine(_restoreCoroutine);
    }

    private void StopAllModeCoroutines()
    {
        if (_rotateCoroutine != null) StopCoroutine(_rotateCoroutine);
        if (_outlineCoroutine != null) StopCoroutine(_outlineCoroutine);
        if (_fadeCoroutine != null) StopCoroutine(_fadeCoroutine);
    }
    private IEnumerator RotateToIdentityThenStartYRotation()
    {
        Quaternion startRotation = transform.rotation;
        Quaternion targetRotation = Quaternion.identity;
        float duration = 0.3f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // 보정
        transform.rotation = targetRotation;

        _rotateSpeed = 100f;
        _direction = Vector3.up;

        StartFadeTouchRange(true);
    }


    public void AdjustOutlineColor(Material targetMaterial)
    {
        if (_renderer == null || _renderer.material == null || targetMaterial == null)
            return;

        Color fromColor = _renderer.material.GetColor("_Outline_Color");
        Color toColor = targetMaterial.GetColor("_Outline_Color");

        if (_outlineCoroutine != null)
            StopCoroutine(_outlineCoroutine);

        _outlineCoroutine = StartCoroutine(AnimateOutlineColorAndSwap(fromColor, toColor, targetMaterial, 0.5f));
    }

    private IEnumerator AnimateOutlineColorAndSwap(Color fromColor, Color toColor, Material targetMaterial, float duration)
    {
        if (_renderer == null || _renderer.material == null)
            yield break;

        float time = 0f;
        while (time < duration)
        {
            time += Time.deltaTime;
            Color current = Color.Lerp(fromColor, toColor, time / duration);
            _renderer.material.SetColor("_Outline_Color", current);
            yield return null;
        }

        _renderer.material.SetColor("_Outline_Color", toColor);
        _renderer.material = targetMaterial;
    }

    private void StartFadeTouchRange(bool isFadeIn)
    {
        if (_currentFadeInState == isFadeIn && _fadeCoroutine != null)
            return;

        if (_fadeCoroutine != null)
            StopCoroutine(_fadeCoroutine);

        _fadeCoroutine = StartCoroutine(FadeTouchRange(isFadeIn));
    }

    private IEnumerator FadeTouchRange(bool isFadeIn)
    {
        if (touchRange == null || display == null || displayVFX == null)
            yield break;

        Vector3 startScale = display.transform.localScale;
        Vector3 targetScale = isFadeIn ? new Vector3(1.5f, 1.5f, 0.125f) : Vector3.zero;

        Vector3 VFXstartScale = displayVFX.transform.localScale;
        Vector3 VFXtargetScale = isFadeIn ? new Vector3(0.4f, 0.3f, 0.4f) : Vector3.zero;

        float duration = 0.3f;
        float timer = 0f;

        while (timer < duration)
        {
            float t = timer / duration;
            display.transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            displayVFX.transform.localScale = Vector3.Lerp(VFXstartScale, VFXtargetScale, t);

            timer += Time.deltaTime;
            yield return null;
        }

        // 마지막 값 강제 세팅 (중단 시에도 정확하게)
        display.transform.localScale = targetScale;
        displayVFX.transform.localScale = VFXtargetScale;

        _fadeCoroutine = null;
        _currentFadeInState = isFadeIn;
    }

    private IEnumerator RestoreOriginalTransform()
    {
        float duration = 0.3f;
        float timer = 0f;

        Vector3 startPos = transform.localPosition;
        Vector3 startScale = transform.localScale;

        while (timer < duration)
        {
            float t = timer / duration;
            transform.localPosition = Vector3.Lerp(startPos, originalLocalPosition, t);
            transform.localScale = Vector3.Lerp(startScale, originalLocalScale, t);
            timer += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = originalLocalPosition;
        transform.localScale = originalLocalScale;
    }

    private IEnumerator CompleteAbsorbMove(Vector3 targetLocalPos, Vector3 targetScale)
    {
        Vector3 startPos = transform.localPosition;
        Vector3 startScale = transform.localScale;

        float duration = 0.3f;
        float timer = 0f;

        while (timer < duration)
        {
            float t = timer / duration;
            transform.localPosition = Vector3.Lerp(startPos, targetLocalPos, t);
            transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            timer += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = targetLocalPos;
        transform.localScale = targetScale;
        
        ChipApply chipApply=GetComponent<ChipApply>();
        chipApply.WatchAbsorb(absorbingTarget);
    }
    private void OnTriggerEnter(Collider other)
    {
      
            if (other.CompareTag("PlayerWatch") && _isAbsorbing && absorbingTarget != null)
            {
                Vector3 targetLocalPos = transform.parent.InverseTransformPoint(absorbingTarget.transform.position);
                Vector3 targetScale = originalLocalScale * 0.5f;

                // 기존 코루틴 중단
                if (_completeAbsorbCoroutine != null)
                    StopCoroutine(_completeAbsorbCoroutine);

                _completeAbsorbCoroutine = StartCoroutine(CompleteAbsorbMove(targetLocalPos, targetScale));
            }
        }
    
} 