using System;
using System.Collections;
using System.Collections.Generic;
using ShapesFX;
using UnityEngine;

public class ConsoleAppereanceControl : MonoBehaviour
{
    [Header("Material 후보 리스트")]
    [SerializeField] private List<Material> materialOptions;

    private Renderer _renderer;

    private Coroutine _outlineCoroutine;
    private SC_EffectControl _SC_EffectControl;

    public DisplayWeapon displayweapon;
    
    
    
    public static ConsoleAppereanceControl Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Start()
    {
        _renderer = GetComponent<Renderer>();
        _SC_EffectControl=GetComponent<SC_EffectControl>();
        ChangeToDefaultMode();
        if (_renderer == null)
        {
            Debug.LogWarning("Renderer를 찾을 수 없습니다.");
        }
    }

    public void Update()
    {
        
    }

    public void ChangeToDefaultMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[0];
            AdjustOutlineColor(movingMat);

            displayweapon.enabled = true;
        }
        
    }
    // 예시 함수: 0번 메터리얼로 변경
   
    public void ChangeToMakingMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[1];
            AdjustOutlineColor(movingMat);
            
        }
    }
    
    public void ChangeToPushedButtonMode()
    {
        SetDynamicMaterial();
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[2];
            AdjustOutlineColor(movingMat);
            displayweapon.enabled = false;
        }
    }

    
    public void ChangeToHackedMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[3];
            AdjustOutlineColor(movingMat);
            displayweapon.enabled = false;
        }
    }
    
    public void ChangeToSpeechMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[4];
            AdjustOutlineColor(movingMat);
            displayweapon.enabled = false;
        }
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

        // 🎯 마지막에 머테리얼 교체
        _renderer.material = targetMaterial;
    }


    public void SetDynamicMaterial()
    {
        _SC_EffectControl.GetRenderer();
    }

    
}