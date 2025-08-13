using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HPIndicator : MonoBehaviour
{
    private TextMeshProUGUI text;
    public Image barImage;  
 
    
    // Start is called before the first frame update
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        UpdateHp();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHp()
    {
        if (barImage ==null||text==null)
            return;
        PlayerStatus player=PlayerStatus.instance;
        text.text = Mathf.Floor(player.getCurrentHpStat()) + "/" + Mathf.Floor(player.getMaxHpStat());
        SetHPBarParcent(player.getMaxHpStat(), player.getCurrentHpStat());
    }
    
    public void SetHPBarParcent(float maxHp, float currentHp)
    {
        barImage.fillAmount = currentHp / maxHp;
    }
}
