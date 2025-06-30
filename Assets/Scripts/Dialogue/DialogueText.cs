using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;


public class DialogueText : MonoBehaviour
{
    
    public static DialogueText Instance { get; private set; }

    
    [Header("UI Components")]
    
    public List<DialogueData>dialogueDatas=new List<DialogueData>();
    public GameObject subtitlePanel;    // 패널 오브젝트 (비활성화 가능)
    public TextMeshProUGUI  subtitleText;           // Text UI
    public float typingSpeed = 0.05f;   // 글자 출력 속도

    private Coroutine _typingCoroutine;

    private void Awake()
    {
        // 싱글턴 초기화
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);  // 씬 전환에도 유지되게 할 경우
    }


    private void Update()
    {
        
    }

    public void PrintDebug(String debugText)
    {
       
        subtitlePanel.SetActive(true);
        subtitleText.text=debugText;
    }
    
    
    public void ShowDialogue(int dataidx)
    {
        if (_typingCoroutine != null)
            StopCoroutine(_typingCoroutine);

        AppereanceController.Instance.ChangeToSpeechMode();
        ConsoleAppereanceControl.Instance.ChangeToSpeechMode();
        subtitlePanel.SetActive(true);
        _typingCoroutine = StartCoroutine(TypeAndSpeak(dialogueDatas[dataidx],dataidx));
    }

    private IEnumerator TypeAndSpeak(DialogueData data,int idx)
    {
        subtitleText.text = "";

        // 사운드 재생 (동시)
        if (data.audioClip != null)
        {
            SoundManager.Instance.PlaySound(data.audioClip);
        }

        foreach (char c in data.text)
        {
            subtitleText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        // 음성 길이에 맞춰 유지 (없으면 2초 유지)
        float waitTime = data.audioClip != null ? data.audioClip.length : 2f;
        yield return new WaitForSeconds(waitTime);

        subtitlePanel.SetActive(false);
        ConsoleAppereanceControl.Instance.ChangeToSpeechMode();
        AppereanceController.Instance.ChangeToDefaultMode();

        switch (idx)
        {
            case 0:
            {
                ShowDialogue(1);
                break;
            } 
            case 1:
            {
                AssistAIController.Instance.SwitchToControlConsole();
                break;
            }
        }
    }
}
