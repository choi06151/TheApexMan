using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.UI;

public class DisplayControl : MonoBehaviour
{
    
    public static DisplayControl Instance { get; private set; }
    [SerializeField]
    private List<GameObject> displayPanel=new List<GameObject>();
    
    [SerializeField]
    private List<Animator> animators=new List<Animator>();
    public AnimatorController boxControllerInverse;
    public AnimatorController boxController;
    public DataSelectInteracter dataSelectInteracter;
    public LevelSelectInteract levelSelectInteract;
    private int _selectedIdx=-1;
    public enum PanelType
    {
        Nothing,
        DataSelect,
        DataDeleteConfirm,
        DataSelectConfirm,
        MappingLoading,
        DefaultUI,
        Tutorial,
        SelectLevel,
        Armory,
        Option,
        LogoutConfirm
    }
    private PanelType _currentPanelType;
    
    public PanelType CurrentPanelType => _currentPanelType;



    public AudioClip uiOpenSfx;
    public AudioClip uiCloseSfx;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void ExitGame()
    {
        Application.Quit();
    }
    public void ChangeDisplay(PanelType panelType)
    {
        _currentPanelType = panelType;
        StartCoroutine(ChangeDisplayRoutine(panelType));
    }

    private IEnumerator ChangeDisplayRoutine(PanelType panelType)
    {
        if (panelType != PanelType.Nothing && panelType != PanelType.DataSelectConfirm &&
            panelType != PanelType.DataDeleteConfirm&&panelType != PanelType.DataSelect)
        {
            SoundManager.Instance.PlaySound(uiCloseSfx);
            //SwitchAnimator(false); //닫히고 
            yield return new WaitForSeconds(0.5f);
        }
        
        SoundManager.Instance.PlaySound(uiOpenSfx);
        if (panelType == PanelType.DefaultUI)
        {
            DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.DefaultUI);
        }


        if (panelType != PanelType.Nothing&&panelType != PanelType.DataSelectConfirm && panelType != PanelType.DataDeleteConfirm&&panelType != PanelType.DataSelect)
        {
            SwitchAnimator(true); //열리기
            OffAllPanels();
            
        }
        
        switch (panelType)
        {
            case PanelType.Nothing:
                break;
            case PanelType.DataSelect:
                dataSelectInteracter.UpdateUI();
                displayPanel[0].SetActive(true);
                displayPanel[1].SetActive(false);
                displayPanel[2].SetActive(false);
                break;
            case PanelType.DataSelectConfirm:
                displayPanel[1].SetActive(true);
                break;
            case PanelType.DataDeleteConfirm:
                displayPanel[2].SetActive(true);
                break;
            case PanelType.MappingLoading:
                displayPanel[3].SetActive(true);
                break;
            case PanelType.DefaultUI:
                displayPanel[4].SetActive(true);
                break;
            case PanelType.Tutorial:
                displayPanel[5].SetActive(true);
                break;
            case PanelType.SelectLevel:
                levelSelectInteract.UpdateUI();
                displayPanel[6].SetActive(true);
                break;
            case PanelType.Armory:
                displayPanel[7].SetActive(true);
                break;
            case PanelType.Option:
                displayPanel[8].SetActive(true);
                break;
            case PanelType.LogoutConfirm:
                displayPanel[4].SetActive(true);
                displayPanel[9].SetActive(true);
                break;
        }
    }

   
   

   

    private void SwitchAnimator(bool isOn)//true는 열리고 false는 닫힘
    {
        if (isOn)
        {
            foreach (Animator animator in animators)
            {
                animator.runtimeAnimatorController=boxController;
                animator.speed = 1.5f;
            }
        }
        else
        {
            foreach (Animator animator in animators)
            {
                animator.runtimeAnimatorController=boxControllerInverse;
                animator.speed = 2;
            }
        }
       
    }

    private void OffAllPanels()
    {
        
        foreach (GameObject panel in displayPanel)
        {
            panel.SetActive(false);
        }
    }
   
}
