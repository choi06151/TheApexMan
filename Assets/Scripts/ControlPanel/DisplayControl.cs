using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DisplayControl : MonoBehaviour
{
    [SerializeField]
    public List<Image> images = new List<Image>();

    private int _currentidx;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchCurrentSelect(bool isUp)
    {
        if (isUp)
        {
            if(_currentidx < 1)
                _currentidx++;
        }
        else
        {
            if(_currentidx >-1)
                _currentidx--;
            
        }

        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        foreach (var image in images)
        {
           image.enabled=false;
        }
        images[_currentidx].enabled=true;
        
    }
    public void SelectCurrentIdx()
    {
        switch (_currentidx)
        {
            case 1: // 로그인 선택
            {
                ControlConsole.Instance.HackedStart();
                break;
            }
            case 0: // 로그아웃 선택
            {

                break;
            }
        }
       
    }
}
