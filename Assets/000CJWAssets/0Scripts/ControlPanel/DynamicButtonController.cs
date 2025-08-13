using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicButtonController : MonoBehaviour
{
    public static DynamicButtonController Instance { get; private set; }
    public enum PadType
    {
        Nothing,
        DataSelect,
        SelectConfirm,
        DefaultUI,
        LevelSelect,
        Armory,
        Option,
    }
    
    [SerializeField]
    private List<ConsoleButton> _allButtons = new List<ConsoleButton>();

    //각 상호작용마다 나오는 모든 버튼 IDX
    private Dictionary<PadType, List<int>> _activeIndicesByPadType = new Dictionary<PadType, List<int>>()
    {
        { PadType.Nothing, new List<int>() },
        { PadType.DataSelect, new List<int> { 0, 29, 31, 33, 38, 40, 42,47,49,51 ,75,77} },
        { PadType.SelectConfirm, new List<int> { 46, 47,51,52,55,56,60,61 } },
        { PadType.DefaultUI, new List<int> { 11, 12, 13,14,15,29,30,31,32,33,47,48,49,50,51,65,66,67,68,69 ,35,44,53} },
        { PadType.LevelSelect, new List<int> { 0, 29, 31, 33, 38, 40, 42,47,49,51,66,67,68 } },
        { PadType.Armory, new List<int> { 57,58,59,66,67,68 } },
        { PadType.Option, new List<int> { 57,58,59,66,67,68 ,19,20,24,25} }
    };
    
    //각 챕터로 넘어가는 역할을 하는 버튼들 
    private Dictionary<PadType, List<int>> _PressButtonByPadType = new Dictionary<PadType, List<int>>()
    {
        { PadType.Nothing, new List<int>() },
        { PadType.DataSelect, new List<int> { 0,75,77} }, 
        { PadType.SelectConfirm, new List<int> { 46, 47,51,52,55,56,60,61 } },
        { PadType.DefaultUI, new List<int> { 11, 12, 13,14,15,29,30,31,32,33,47,48,49,50,51,65,66,67,68,69,35,44,53 } },
        { PadType.LevelSelect, new List<int> { 0,66,67,68 } },
        { PadType.Armory, new List<int> { 57,58,59,66,67,68 } },
        { PadType.Option, new List<int> { 57,58,59,66,67,68,19,20,24,25 } }
    };
    
    // 각 PadType마다 묶어서 눌려야 하는 버튼 그룹들
    private Dictionary<PadType, List<List<int>>> _groupedButtonsByPadType = new Dictionary<PadType, List<List<int>>>
    {
        {
            PadType.DataSelect,
            new List<List<int>>
            {
                
                new List<int> { 29, 38, 47 },
                new List<int> { 31, 40, 49 },
                new List<int> { 33, 42, 51 }
            }
        },
        {
            PadType.SelectConfirm,
            new List<List<int>>
            {
                    
                new List<int> { 46,47,55,56},
                new List<int> { 51, 52, 60,61 },
              
            }
        },
            {
            PadType.DefaultUI,
            new List<List<int>>
            {
                    
                new List<int> { 11, 12, 13,14,15 }, //실행
                new List<int> { 29,30,31,32,33 }, //무기고 
                new List<int> { 47,48,49,50,51 }, // 옵션
                new List<int> { 65,66,67,68,69 }, //접속종료
                new List<int> { 35,44,53 }//튜토리얼 버튼
            }
        },
        {
            PadType.LevelSelect,
            new List<List<int>>
            {
                new List<int> { 29, 38, 47 },
                new List<int> { 31, 40, 49 },
                new List<int> { 33, 42, 51 },
                new List<int> { 66, 67, 68 }
            }
        },
        {
            PadType.Armory,
            new List<List<int>>
            {
                
                new List<int> { 57,58,59,66,67,68}
            }
        },
        {
            PadType.Option,
            new List<List<int>>
            {
                
                new List<int> { 57,58,59,66,67,68},
                new List<int> { 19,20},
                new List<int> { 24,25}
            }
        }
        // 필요 시 다른 PadType도 추가
    };

    
    
    private PadType _currentPadType = PadType.Nothing;

    public AudioClip pushButtonSfx;
    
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
    
    // Start is called before the first frame update
    void Start()
    {
        _allButtons = new List<ConsoleButton>(FindObjectsOfType<ConsoleButton>());
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(_currentPadType);
    }


    public void SwitchStatus(PadType targetType)
    {
        _currentPadType = targetType;
    
        OffAllButtons();

        if (_activeIndicesByPadType.TryGetValue(_currentPadType, out var activeIdxList))
        {
            // 눌릴 수 있는 버튼 idx 리스트 가져오기
            _PressButtonByPadType.TryGetValue(_currentPadType, out var pressableList);

            foreach (var button in _allButtons)
            {
                if (activeIdxList.Contains(button.buttonIdx))
                {
                    if (pressableList.Contains(button.buttonIdx))
                    {
                        button.SetButton(false); // 누르는 동작 없음 (딸깍용)
                    }
                    else
                    {
                        button.SetButton(true); // 푸시 동작 있음
                    }
                    
                }
            }
        }
    }

    
    public void PressedButton(int buttonIdx)//실제 버튼에 따른 상호작용
    {
        SoundManager.Instance.PlaySound(pushButtonSfx);
        switch (_currentPadType)
        {
            case PadType.Nothing:
            {
                break;
            }
            case PadType.DataSelect:
            {
               
                if (buttonIdx == 0) //게임종료
                {
                    DisplayControl.Instance.ExitGame();
                }
                else if (buttonIdx == 29 || buttonIdx == 38|| buttonIdx == 47)//data1선택
                {
                    ControlCenter.Instance.SelectData(0);
                }
                else if (buttonIdx == 31 || buttonIdx == 40 || buttonIdx == 49)//data2선택
                {
                    ControlCenter.Instance.SelectData(1);
                }
                else if (buttonIdx == 33 || buttonIdx == 42 || buttonIdx == 51)//data3선택
                {
                    ControlCenter.Instance.SelectData(2);
                }
                else if (buttonIdx == 75)//선택
                {
                    OffAllButtons();
                    ControlCenter.Instance.FixData();
                }
                else if (buttonIdx == 77)//삭제
                {
                   OffAllButtons();
                   ControlCenter.Instance.DeleteData();
                }
                break;
            }
            case PadType.Armory:
            {
                
                if (buttonIdx == 57 || buttonIdx == 58 || buttonIdx == 59 || buttonIdx == 66 || buttonIdx == 67 ||
                    buttonIdx == 68) 
                {
                    if (DisplayControl.Instance.CurrentPanelType == DisplayControl.PanelType.Armory)//아머리 상태에서라면
                    {
                        ArmoryScript.instance.CloseArmory();
                        
                    }
                    else if(DisplayControl.Instance.CurrentPanelType==DisplayControl.PanelType.Tutorial)
                    {
                        ControlCenter.Instance.CloseTutorial();
                    }
                    GameManager.instance.SetState(GameManager.GameState.WaitingToStart);
                    ControlCenter.Instance.DefualtUIOn();
                }

                break;
            }
            case PadType.DefaultUI:
            {
                OffAllButtons();
                if (buttonIdx == 11 || buttonIdx == 12 || buttonIdx == 13|| buttonIdx == 14||buttonIdx == 15)//수락
                {
                    ControlCenter.Instance.SelectLevel();
                }else if (buttonIdx == 29 || buttonIdx == 30 || buttonIdx == 31|| buttonIdx == 32 || buttonIdx == 33)//무기고 열람
                {
                    ControlCenter.Instance.OpenArmory();
                }
                else if (buttonIdx == 47 || buttonIdx == 48 || buttonIdx == 49 || buttonIdx == 50 || buttonIdx == 51) // 옵션 
                {
                    ControlCenter.Instance.OpenOption();
                }
                else if (buttonIdx == 65 || buttonIdx == 66 || buttonIdx == 67|| buttonIdx == 68 || buttonIdx == 69)//로그아웃 
                {
                    ControlCenter.Instance.LogoutConfirm();
                    
                }
                else if (buttonIdx == 35 || buttonIdx == 44 || buttonIdx == 53) //튜토리얼 
                {
                    
                    ControlCenter.Instance.TutorialSelect();
                }
                
                break;
            }
            case PadType.LevelSelect:
            {
                if (buttonIdx == 0) //이전으로 
                {
                    ControlCenter.Instance.DefualtUIOn();
                }
                else if (buttonIdx == 29 || buttonIdx == 38|| buttonIdx == 47)//easy선택
                {
                    GameManager.instance.EnemySettingByDifficulty(GameManager.GameDifficulty.Easy);
                    ControlCenter.Instance.SelectData(3);
                }
                else if (buttonIdx == 31 || buttonIdx == 40 || buttonIdx == 49)//normal선택
                {
                    GameManager.instance.EnemySettingByDifficulty(GameManager.GameDifficulty.Normal);
                    ControlCenter.Instance.SelectData(4);
                }
                else if (buttonIdx == 33 || buttonIdx == 42 || buttonIdx == 51)//hard선택
                {
                    GameManager.instance.EnemySettingByDifficulty(GameManager.GameDifficulty.Hard);
                    ControlCenter.Instance.SelectData(5);
                }
                else if (buttonIdx == 66 || buttonIdx == 67 || buttonIdx == 68)//start
                {
                    OffAllButtons();
                    ControlCenter.Instance.StartGame();
                }
                
                break;
            }
            case PadType.SelectConfirm:
            {
               
                if (buttonIdx == 46 || buttonIdx == 47 || buttonIdx == 55|| buttonIdx == 56)//수락
                {
                    if (DisplayControl.Instance.CurrentPanelType == DisplayControl.PanelType.DataSelectConfirm) //데이터 선택 수락 
                    {
                        OffAllButtons();
                        ControlCenter.Instance.DataLoad();
                        ControlCenter.Instance.MappingStart();
                    }
                    else if(DisplayControl.Instance.CurrentPanelType == DisplayControl.PanelType.DataDeleteConfirm) //데이터 삭제 수락 
                    {
                        ControlCenter.Instance.ConfirmDeleteData();
                        //데이터 삭제해야함
                    }
                    else if (DisplayControl.Instance.CurrentPanelType == DisplayControl.PanelType.LogoutConfirm)//로그아웃 수락
                    {
                        ControlCenter.Instance.SelectLogout();
                    }
                   
                } else if (buttonIdx == 50 || buttonIdx == 51|| buttonIdx == 60|| buttonIdx == 61)//거절
                {
                    if (DisplayControl.Instance.CurrentPanelType == DisplayControl.PanelType.DataSelectConfirm)//데이터 선택 거절
                    {
                        OffAllButtons();
                        ControlCenter.Instance.SelectDataStart();
                    }
                    else if(DisplayControl.Instance.CurrentPanelType == DisplayControl.PanelType.DataDeleteConfirm) // 데이터 삭제 거절
                    {
                        OffAllButtons();
                        
                        ControlCenter.Instance.SelectDataStart();
                    }
                    else if (DisplayControl.Instance.CurrentPanelType == DisplayControl.PanelType.LogoutConfirm)//로그아웃 거절
                    {
                        OffAllButtons();
                        ControlCenter.Instance.DefualtUIOn();
                    }
                    
                }
                
                break;
            }
            case PadType.Option:
            {

                if (buttonIdx == 57 || buttonIdx == 58 || buttonIdx == 59 || buttonIdx == 66 || buttonIdx == 67 ||
                    buttonIdx == 68)
                {
                    ControlCenter.Instance.DefualtUIOn();
                }
                else if (buttonIdx == 19 || buttonIdx == 20)//끄기
                {
                    SoundManager.Instance.VolumeOnOff(false);
                }
                else if (buttonIdx == 24 || buttonIdx == 25)//켜기
                {
                    SoundManager.Instance.VolumeOnOff(true);
                }

                break;
            }
        }
    }

    public void OffAllButtons()
    {
        foreach (var button in _allButtons) //모든 버튼끄기
        {
            button.OnOffButton(false);
        }
    }
    
    public List<int> GetLinkedGroup(int buttonIdx)
    {
        if (_groupedButtonsByPadType.TryGetValue(_currentPadType, out var groups))
        {
            foreach (var group in groups)
            {
                if (group.Contains(buttonIdx))
                    return group;
            }
        }
        return null; // 해당 그룹 없음
    }

    public ConsoleButton GetButtonByIdx(int buttonIdx)
    {
        return _allButtons.Find(b => b.buttonIdx == buttonIdx);
    }


    public void AllButtonsOnCoolTime()
    {
        foreach (var button in _allButtons)
        {
            button.MakeCoolTime();
        }
    }

}
