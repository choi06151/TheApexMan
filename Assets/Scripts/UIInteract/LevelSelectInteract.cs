using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectInteract : MonoBehaviour
{
    [SerializeField]private List<Image> _StageBar=new List<Image>(); //0쉬움  1 보통  2 어려움
    [SerializeField]private List<TextMeshProUGUI>_maxClearStage=new List<TextMeshProUGUI>();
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
       
            PlayerData data=GameManager.instance.currentplayerData; //플레이어 데이터를 가져와서 
            _StageBar[0].fillAmount = data.GetClearedStage(GameManager.GameDifficulty.Easy)*0.115f;;
            _maxClearStage[0].text = "기록 : "+data.GetClearedStage(GameManager.GameDifficulty.Easy);
            _StageBar[1].fillAmount = data.GetClearedStage(GameManager.GameDifficulty.Normal)*0.115f;;
            _maxClearStage[1].text = "기록 : "+data.GetClearedStage(GameManager.GameDifficulty.Normal);
            _StageBar[2].fillAmount = data.GetClearedStage(GameManager.GameDifficulty.Hard)*0.115f;;
            _maxClearStage[2].text = "기록 : "+data.GetClearedStage(GameManager.GameDifficulty.Hard);
            
        
        
    }
    
}
