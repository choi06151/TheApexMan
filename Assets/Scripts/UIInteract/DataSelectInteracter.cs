using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DataSelectInteracter : MonoBehaviour
{
    [SerializeField]private List<Image> _dfficultyBar=new List<Image>(); //012 345 678
    [SerializeField]private List<TextMeshProUGUI>_collectedText=new List<TextMeshProUGUI>();//0 1 2
    [SerializeField]private List<TextMeshProUGUI> _playTimeText=new List<TextMeshProUGUI>();//0 1 2
    
   
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void UpdateUI()
    {
        for (int i = 0; i < 3; i++) // 총 3번 진행 
        {
            int j = i * 3;
            PlayerData data=SaveManager.Instance.GetPlayerData(i); //플레이어 데이터를 가져와서 
            _dfficultyBar[j].fillAmount=data.GetClearedStage(GameManager.GameDifficulty.Easy)*0.115f;
            _dfficultyBar[j+1].fillAmount=data.GetClearedStage(GameManager.GameDifficulty.Normal)*0.115f;
            _dfficultyBar[j+2].fillAmount=data.GetClearedStage(GameManager.GameDifficulty.Hard)*0.115f;
            
            _collectedText[i].text = "모은 무기 개수 :" + data.GetCollectedWeaponAmount();
            _playTimeText[i].text = "누적 플레이 시간 : " + data.GetAllPlayTime();

            
        }
        
    }
}
