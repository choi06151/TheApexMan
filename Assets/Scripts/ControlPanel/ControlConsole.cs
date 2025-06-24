using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ControlConsole : MonoBehaviour
{
    public List<ConsoleButton> buttons = new List<ConsoleButton>();
    
    private List<Collider> fingersInside = new List<Collider>();
    private Collider _ControlConsoleCollider;
    private DisplayControl _displayControl;
    
    
    [Header("Materials")]
    public Material hackedMaterial;

    private Renderer _displayRenderer;
    private Renderer _vfxRenderer;
    
    public GameObject console;
    public GameObject display;
    public GameObject displayVFX;

    
    
    public static ControlConsole Instance { get; private set; }

    // Start is called before the first frame update
    private bool _ishandIn;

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


    void Start()
    {
        _displayControl = GetComponent<DisplayControl>();
        _ControlConsoleCollider = GetComponent<Collider>();
        _ControlConsoleCollider.enabled = false;

        _displayRenderer = display.GetComponent<Renderer>();
        _vfxRenderer = displayVFX.GetComponentInChildren<Renderer>();
    }

    // Update is called once per frame
    void Update()
    {

    }


    public void SetUpConSole()
    {

    }

    public void MakeControlConsole()
    {
        // 1. 기준 위치 (회전 계산용으로 먼저 저장)
        Vector3 basePos = AssistAIController.Instance.transform.position;

// 2. 회전 방향 계산 (원래 위치에서 카메라 방향)
        Vector3 dir = Camera.main.transform.position - basePos;
        dir.y = 0f;

        if (dir != Vector3.zero)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            lookRot *= Quaternion.Euler(0, 180f, 0); // 뒤돌기

            // XZ 고정, Y만 반영
            transform.rotation = Quaternion.Euler(0f, lookRot.eulerAngles.y, 0f);
        }

// 3. 위치 설정: 기준 위치에서 X +0.2, Y -0.3
        transform.position = new Vector3(basePos.x + 0.5f, basePos.y - 0.3f, basePos.z);


        ConsoleSizeControl(false);
    }


    public void ConsoleSizeControl(bool shrink)
    {
        StopAllCoroutines();
        ConsoleAppereanceControl.Instance.ChangeToMakingMode();
        StartCoroutine(ConsoleScaleOverTime(shrink));
    }

    private IEnumerator ConsoleScaleOverTime(bool shrink)
    {
        float duration = 1.5f;
        float elapsed = 0f;

        Vector3 startScale = console.transform.localScale;
        Vector3 endScale = shrink ? Vector3.zero : new Vector3(30f, 20f, 20f);

        while (elapsed < duration)
        {
            console.transform.localScale = Vector3.Lerp(startScale, endScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }


        console.transform.localScale = endScale;

        if (shrink)
        {
            AssistAIController.Instance.SwitchToAssistAI();
        }
        else
        {
            DisplayVFXSizeControl(false);
        }
        

    }

    public void DisplayVFXSizeControl(bool shrink)
    {
        StopAllCoroutines();
        StartCoroutine(DisplayVFXScaleOverTime(shrink));
    }

    private IEnumerator DisplayVFXScaleOverTime(bool shrink)
    {
        float duration = 1.5f;
        float elapsed = 0f;

        Vector3 startScale = displayVFX.transform.localScale;
        Vector3 endScale = shrink ? Vector3.zero : Vector3.one * 0.1f;

        while (elapsed < duration)
        {
            displayVFX.transform.localScale = Vector3.Lerp(startScale, endScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        displayVFX.transform.localScale = endScale;
        DisplaySizeControl(false);
    }

    public void DisplaySizeControl(bool shrink)
    {
        StopAllCoroutines();
        StartCoroutine(DisplayScaleOverTime(shrink));
    }

    private IEnumerator DisplayScaleOverTime(bool shrink)
    {
        float duration = 1.5f;
        float elapsed = 0f;

        Vector3 startScale = display.transform.localScale;
        Vector3 endScale = shrink ? Vector3.zero : new Vector3(1f, 0.4f, 0.05f);

        while (elapsed < duration)
        {
            display.transform.localScale = Vector3.Lerp(startScale, endScale, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        ConsoleAppereanceControl.Instance.ChangeToDefaultMode();
        _ControlConsoleCollider.enabled = true;
        SetAllButtonStatus(true);
        display.transform.localScale = endScale;
    }

    public void HackedStart()
    {
        _ControlConsoleCollider.enabled = false;
        SetAllButtonStatus(false);
        DialogueText.Instance.ShowDialogue(1);
        ConsoleAppereanceControl.Instance.ChangeToHackedMode();

        StartCoroutine(HackedEffect());
    }
    
    
    
    private IEnumerator HackedEffect()
    {
        // 1. 머티리얼 변경
        if (_displayRenderer != null)
            _displayRenderer.material = hackedMaterial;

        if (_vfxRenderer != null)
            _vfxRenderer.material = hackedMaterial;

        // 2. 깜빡이기 (1초 동안 0.2초 간격 토글)
        float duration = 5f;
        float blinkInterval = 0.2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            bool isActive = display.activeSelf;

            display.SetActive(!isActive);
            displayVFX.SetActive(!isActive);

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        // 3. 최종 비활성화
        display.SetActive(false);
        displayVFX.SetActive(false);
        
        ConsoleSizeControl(true);
        
    }
    
    
    public void PushedButton(ConsoleButton.Type inputType)
    {
        if (inputType == ConsoleButton.Type.LeftButton)
        {
            _displayControl.SwitchCurrentSelect(true);
        }
        else if (inputType == ConsoleButton.Type.RightButton)
        {
            _displayControl.SwitchCurrentSelect(false);
        }
        else
        {
            _displayControl.SelectCurrentIdx();
        }
    }
    


    public void SetAllButtonStatus(bool status)
    {
        foreach (ConsoleButton button in buttons)
        {
            button.OnOffButton(status);
        }
    }



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerFinger") && !fingersInside.Contains(other))
        {
            fingersInside.Add(other);
            if (fingersInside.Count == 1)
            {
                ConsoleAppereanceControl.Instance.ChangeToPushedButtonMode();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (fingersInside.Contains(other))
        {
            fingersInside.Remove(other);
            if (fingersInside.Count == 0)
            {
                ConsoleAppereanceControl.Instance.ChangeToDefaultMode();
            }
        }
    }


}
