using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlCenter : MonoBehaviour
{
    public static ControlCenter Instance { get; private set; }
    
    private int _selectedIdx = -1;
    [SerializeField]
    private List<GameObject> outlineList=new List<GameObject>();
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            GameManager.instance.SetCurrentPlayData(SaveManager.Instance.GetPlayerData(1)); // 우선 플레이어 데이터를 가져오고 
        }
    }

    public void SelectDataStart() //최초 데이터 선택 
    {
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.DataSelect);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.DataSelect);
    }

    
    
    public void FixData() // 각 버튼에 따라 아웃라인 만들어야함 
    {
        if (_selectedIdx == -1) //만약 아무 선택을 안한 상태라면
        {
            DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.DataSelect);
            DialogueText.Instance.PrintDebug("there is no selected data");
            return;
        }

       
        DataConfirm();
        
    }
    public void DeleteData() // 각 버튼에 따라 아웃라인 만들어야함 
    {
        if (_selectedIdx == -1) //만약 아무 선택을 안한 상태라면
        {
            DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.DataSelect);
            DialogueText.Instance.PrintDebug("there is no selected data");
            return;
        }

        
        DeleteDataConfirm();
        
    }
    
    public void SelectData(int idx) // 각 버튼에 따라 아웃라인 만들어야함 
    {
        _selectedIdx = idx;
        
       
        foreach (GameObject outline in outlineList)
        {
            outline.SetActive(false);
        }
        
        if(idx != -1)
            outlineList[_selectedIdx].SetActive(true);
            
    }
    
    
    
    
    
    
    public void DeleteDataConfirm() //데이터 선택 확인 
    {
        
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.DataDeleteConfirm);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.SelectConfirm);
    }
    
    
    public void DataConfirm() //데이터 선택 확인 
    {
        
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.DataSelectConfirm);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.SelectConfirm);
    }

    public void DataLoad()
    {
        
        GameManager.instance.SetCurrentPlayData(SaveManager.Instance.GetPlayerData(_selectedIdx)); // 우선 플레이어 데이터를 가져오고 
        
        SelectData(-1);
        //_selectedIdx = -1;
    }
    
    public void MappingStart() //매핑시작
    {
        DialogueText.Instance.ShowDialogue(3);
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.MappingLoading); //디스플레이변경
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.Nothing);//키보드변경
        FindWallAndBroker.Instance.spaceMappingController.MakeMRRoom();
    }

    public void DefualtUIOn() //기본 UIOn
    {
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.DefaultUI);
    }

    public void SelectLevel() //난이도 선택 
    {
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.SelectLevel);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.LevelSelect);
    }

    public void OpenArmory() //무기고 열람
    {
		ArmoryScript.instance.MakeArmory();
        GameManager.instance.SetState(GameManager.GameState.WeaponSelect);
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.Armory);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.Armory);

        if (GameManager.instance.isFirstDataSelected)
        {
            DialogueText.Instance.ShowDialogue(60);
        }
    }

    public void OpenOption() // 옵션 선택
    {
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.Option);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.Option);
    }

    public void TutorialSelect()
    {
        GameManager.instance.SetState(GameManager.GameState.WeaponSelect);
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.Tutorial);
        FindWallAndBroker.Instance.spaceMappingController.SwitchAllCubes(false);
        DialogueText.Instance.ShowDialogue(19);//20~25IDX //튜토리얼 스타트 
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.Armory);
    }

    public void CloseTutorial() // 튜토리얼이 시작될때 등장한 적이나 모든것들파괴
    {
        FindWallAndBroker.Instance.spaceMappingController.SwitchAllCubes(true);
        DialogueText.Instance.StopDialogue();
    }
    public void LogoutConfirm()
    {
        DisplayControl.Instance.ChangeDisplay(DisplayControl.PanelType.LogoutConfirm);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.SelectConfirm);
    }
    
    public void SelectLogout() // 로그아웃선택
    {
        GameManager.instance.DataUseEnd();
        FindWallAndBroker.Instance.spaceMappingController.RemoveMRRoom();
    }

    public void ConfirmDeleteData()
    {
        SaveManager.Instance.InitPlayerData(_selectedIdx);
        SelectDataStart();
        SelectData(-1);
    }
    public void StartGame()
    {
        if (_selectedIdx == -1) //만약 아무 선택을 안한 상태라면
        {
            DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.LevelSelect);
            DialogueText.Instance.PrintDebug("there is no selected level");
            return;
        }

        ControlConsole.Instance.HackedStart();
        //게임 스타트

    }    
    
    
    
    
    
    
}
