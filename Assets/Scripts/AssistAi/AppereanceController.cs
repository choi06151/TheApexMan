using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AppereanceController : MonoBehaviour
{
    [Header("Material 후보 리스트")]
    [SerializeField] private List<Material> materialOptions;

    private Renderer _renderer;

    private Coroutine _outlineCoroutine;
    private float _rotateSpeed = 0;
    private Vector3 _direction = new Vector3(0, 1, 0);

    
    
    
    public static AppereanceController Instance { get; private set; }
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
        ChangeToDefaultMode();
        if (_renderer == null)
        {
            Debug.LogWarning("Renderer를 찾을 수 없습니다.");
        }
    }

    public void Update()
    {
        transform.Rotate(_direction * _rotateSpeed * Time.deltaTime);
    }

    public void ChangeToDefaultMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[0];
            AdjustOutlineColor(movingMat);
        }

        _rotateSpeed = 50f;
        _direction = Vector3.Lerp(_direction, Vector3.zero, Time.deltaTime * 1);
        
        
    }
    // 예시 함수: 0번 메터리얼로 변경
   
    public void ChangeToMovingMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[1];
            AdjustOutlineColor(movingMat);
            _rotateSpeed = 300f;
            _direction = Vector3.Lerp(_direction, Vector3.zero, Time.deltaTime * 1);
        }
    }
    
    public void ChangeToSpeechMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[2];
            AdjustOutlineColor(movingMat);
            _rotateSpeed = 0f;
            _direction = Vector3.Lerp(_direction, Vector3.zero, Time.deltaTime * 5);
        }
    }

    
    public void ChangeToHackedMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[3];
            AdjustOutlineColor(movingMat);
            _rotateSpeed = 0f;
            _direction = Vector3.Lerp(_direction, Vector3.zero, Time.deltaTime * 5);
        }
    }
    
    public void ChangeToTryRecoverMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[4];
            AdjustOutlineColor(movingMat);
            _rotateSpeed = 50f;
            _direction = Vector3.Lerp(_direction, Vector3.zero, Time.deltaTime * 5);
        }
    }
    public void ChangeToRoadingMode()
    {
        if (_renderer != null && materialOptions.Count > 0)
        {
            Material movingMat = materialOptions[5];
            AdjustOutlineColor(movingMat);
            _rotateSpeed = 50f;
            _direction = Vector3.Lerp(_direction, Vector3.zero, Time.deltaTime * 5);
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

    
}