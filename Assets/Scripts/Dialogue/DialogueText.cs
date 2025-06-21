using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;


public class DialogueText : MonoBehaviour
{
    
    public static DialogueText Instance { get; private set; }

    [Header("UI Components")]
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

    public void ShowDialogue(string dialogue)
    {
        if (_typingCoroutine != null)
            StopCoroutine(_typingCoroutine);

        subtitlePanel.SetActive(true);
        _typingCoroutine = StartCoroutine(TypeText(dialogue));
    }

    private IEnumerator TypeText(string text)
    {
        subtitleText.text = "";
        foreach (char c in text)
        {
            subtitleText.text += c;
            yield return new WaitForSeconds(typingSpeed);
        }

        yield return new WaitForSeconds(2f);
        subtitlePanel.SetActive(false);
    }
}
