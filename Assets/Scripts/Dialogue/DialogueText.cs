using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor.Animations;
using DG.Tweening; // DOTween 네임스페이스 추가

public class DialogueText : MonoBehaviour
{
    public static DialogueText Instance { get; private set; }

    [Header("UI Components")]
    public GameObject warningImage;
    public Animator warningAnimator;
    public AnimatorController boxControllerInverse;
    public AnimatorController boxController;

    public List<DialogueData> dialogueDatas = new List<DialogueData>();
    public GameObject subtitlePanel;
    public TextMeshProUGUI subtitleText;
    public float typingSpeed = 0.05f; // 글자당 출력 속도

    private Tween _typingTween; // DOTween 타이핑 트윈 저장용
    private float _lastAudioLength = 0f; // 마지막으로 재생한 오디오 길이 저장

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        warningAnimator = warningImage.AddComponent<Animator>();
    }

    public void PrintDebug(string debugText)
    {
        subtitlePanel.SetActive(true);
        subtitleText.text = debugText;
    }

    /// <summary>
    /// 대사 출력 시작
    /// </summary>
    public void ShowDialogue(int dataIdx)
    {
        OpenWindow();
        DOVirtual.DelayedCall(1.5f, () => StartDialogue(dataIdx)); // 1.5초 후 시작
    }

    private void StartDialogue(int dataIdx)
    {
        var data = dialogueDatas[dataIdx];
        subtitlePanel.SetActive(true);

        // 사운드 재생
        _lastAudioLength = 0f;
        if (data.audioClip != null)
        {
            SoundManager.Instance.PlaySound(data.audioClip);
            _lastAudioLength = data.audioClip.length;
        }

        // 타이핑 시작 시간 기록
        float typingStartTime = Time.time;

        // DOTween 타이핑 시작
        StartTyping(data.text, typingSpeed, () =>
        {
            // 타이핑 완료 시점 계산
            float typingDuration = Time.time - typingStartTime;

            // 오디오가 더 길면, 타이핑 완료 후 최소 0.5초 후에 다음으로 넘어감
            if (_lastAudioLength > typingDuration)
            {
                DOVirtual.DelayedCall(0.5f, () =>
                {
                    HandleDialogueFlow(dataIdx);
                });
            }
            else
            {
                // 타이핑이 더 오래 걸렸다면 바로 다음으로 이동
                HandleDialogueFlow(dataIdx);
            }
        });
    }

    /// <summary>
    /// DOTween을 사용한 타이핑
    /// </summary>
    private void StartTyping(string fullText, float charInterval, Action onComplete)
    {
        subtitleText.text = "";
        _typingTween?.Kill();

        int currentIndex = 0;
        _typingTween = DOVirtual.DelayedCall(charInterval, () => { })
            .SetLoops(fullText.Length)
            .OnStepComplete(() =>
            {
                subtitleText.text += fullText[currentIndex];
                currentIndex++;
            })
            .OnComplete(() => onComplete?.Invoke());
    }

    /// <summary>
    /// 대사 종료 후 다음 흐름 처리
    /// </summary>
    private void HandleDialogueFlow(int idx)
    {
       
        switch (idx)
        {
            case 0: ShowDialogue(1); break;
            case 1:
                CloseText(_lastAudioLength);
                AssistAIController.Instance.SwitchToControlConsole();
                break;
            case 19: ShowDialogue(20); break;//챕터  튜토리얼을 시작하겠습니다 
            case 20: ShowDialogue(21); break;//게임에서 플레이어는 자신의 손 모양에 따라 무기를 생성할 수 있습니다 
            case 21: ShowDialogue(22); break;//각 손을 주먹을 쥐면 단검 , 중지와 검지 단 두개만 편 상태에서는 투척류 무기가 장착 됩니다 
            case 22:
                ShowDialogue(40); TutorialHandler.Instance.CheckWeaponCreated(); break;//각 무기를 장착 하여 몰려오는 적들을 물리치면 됩니다
            case 23: ShowDialogue(24); break;//연습용 봇을 소환해 드리겠습니다
            case 24: FindWallAndBroker.Instance.enemySpawner.SpawnTutorialEnemy(); ShowDialogue(25); break;// 적들이 공격하기 전, 플레이어는 적의 예상 공격 위치를 동그라미 이펙트로 확인할 수 있습니다 
            case 25: ShowDialogue(26); break;//작은 동그라미 이펙트는 생긴 후 큰 동그라미를 향해 크기가 커집니다  
            case 26: ShowDialogue(41); TutorialHandler.Instance.CheckParingSuccessed(); break;//튜토리얼을 위한 챕터 두개의 동그라미 이펙트가 겹쳐지는 타이밍에 플레이어의 무기를 해당위치로 가져다 된다면 패링에 성공하게 됩니다
            case 27: ShowDialogue(28); break;//게임에서 라운드가 끝나면 특성칩을 선택 할 수 있습니다
            case 28: TutorialHandler.Instance.CreateTraitChipForTutorial(); ShowDialogue(29); break; //특성 칩은 3가지가 등장하며 플레이어는 3가지중 하나만 선택할 수 있습니다 
            case 29: ShowDialogue(30); break;//이 특성칩은 플레이어의 왼손 , 혹은 오른손 둘 중 하나에 적용 할 수 있습니다 .
            case 30: ShowDialogue(31); break;//칩을 획득하는 방법을 알려 드리겠습니다
            case 31: ShowDialogue(32); break;//플레이어의 손가락 근처에 가져다 된후 손가락으로 집으면 해당 칩이 손가락을 따라오기 시작합니다 
            case 32: ShowDialogue(42);  TutorialHandler.Instance.CheckTraitChipAbsorbed(); break;//이후 따라오는 특성칩을 플레이어가 적용하고 싶은 손의 손목에 있는 시계 근처에 가져다 되면 흡수됩니다.
            case 33: ShowDialogue(34); break; //성공적으로 흡수가 되었다면 다음 전투부터 해당 손 위치에 특성칩 내용에 해당하는 효과가 적용되게 됩니다 
            case 34: ShowDialogue(43); TutorialHandler.Instance.CheckPlayerSawTraitUi(); break;//전투 중에 자신이 어떤 특성들을 획득 했는지 확인하고 싶다면 해당 위치의 시계를 바라보면 됩니다 
            case 35: ShowDialogue(36); break;//이상으로 튜토리얼을 마치겠습니다
            case 36:
                CloseText(_lastAudioLength);
                ControlCenter.Instance.CloseTutorial();
                GameManager.instance.SetState(GameManager.GameState.WaitingToStart);
                ControlCenter.Instance.DefualtUIOn();
                break;
            case 40:
                break;
            case 41:
                break;
            case 42:
                break;
            case 43:
                break;
            case 51: ShowDialogue(52);
                break;
            case 52: ShowDialogue(53);
                break;
            case 53: ShowDialogue(54);
                break;
            case 54: 
                GameManager.instance.GetFirstItemReward(); ShowDialogue(55);
                break;
            case 55: ShowDialogue(56);
                break;
            case 60: ShowDialogue(61);
                break;
            case 61: ShowDialogue(62);
                break;
            case 62: ShowDialogue(63);
                break;
            case 65: ShowDialogue(66);
                break;
            case 66: ShowDialogue(67);
                break;
            case 70: ShowDialogue(71);
                break;
            default:
                CloseText(_lastAudioLength);
                break;
        }
    }

    /// <summary>
    /// 강제 종료 (중간에 끊기)
    /// </summary>
    public void StopDialogue()
    {
        _typingTween?.Kill(); // DOTween 트윈 종료
        SoundManager.Instance.StopSound();
        subtitleText.text = "";
        CloseText(0f); // 즉시 닫힘
    }

    private void OpenWindow()
    {
        subtitleText.text = "";
        warningAnimator.runtimeAnimatorController = boxController;
        warningAnimator.speed = 1;
        subtitlePanel.SetActive(true);
    }

    /// <summary>
    /// 자연스럽게 닫기 (오디오 길이에 맞춤)
    /// </summary>
    private void CloseText(float audioLength)
    {
        StartCoroutine(CloseTextRoutine(audioLength));
    }

    private IEnumerator CloseTextRoutine(float audioLength)
    {
        warningAnimator.runtimeAnimatorController = boxControllerInverse;

        // 닫힘 애니메이션을 오디오 길이에 맞춤 (최소 0.5초)
        float animTime = Mathf.Max(audioLength, 0.5f);
        yield return new WaitForSeconds(animTime);

        ConsoleAppereanceControl.Instance.ChangeToSpeechMode();
        AppereanceController.Instance.ChangeToDefaultMode();
        subtitlePanel.SetActive(false);
    }
}
