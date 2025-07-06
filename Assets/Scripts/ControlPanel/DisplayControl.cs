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
    
    private int _selectedIdx=-1;
    public enum PanelType
    {
        Nothing,
        DataSelect,
        DataSelectConfirm,
        MappingLoading,
        DefaultUI,
        SelectLevel,
        Armory
    }
    private PanelType _currentPanelType;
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
        DontDestroyOnLoad(gameObject);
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
        if(panelType!=PanelType.DataSelect)
            SwitchAnimator(false);

        // 1.5초 기다리기
        yield return new WaitForSeconds(0.5f);


        if (panelType != PanelType.DataSelect)
        {
            SwitchAnimator(true);
            OffAllPanels();
        }

        switch (panelType)
        {
            case PanelType.Nothing:
                break;
            case PanelType.DataSelect:
                displayPanel[0].SetActive(true);
                break;
            case PanelType.DataSelectConfirm:
                displayPanel[0].SetActive(true);
                displayPanel[1].SetActive(true);
                break;
            case PanelType.MappingLoading:
                displayPanel[2].SetActive(true);
                break;
            case PanelType.DefaultUI:
                displayPanel[3].SetActive(true);
                break;
            case PanelType.SelectLevel:
                displayPanel[4].SetActive(true);
                break;
            case PanelType.Armory:
                displayPanel[5].SetActive(true);
                break;
        }
    }

   
   

    public void DeleteData()
    {
        
    }

   

    public void OpenDefaultUI()
    {
        ChangeDisplay(PanelType.DefaultUI);
        DynamicButtonController.Instance.SwitchStatus(DynamicButtonController.PadType.DefaultUI);
    }


    private void SwitchAnimator(bool isOn)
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
