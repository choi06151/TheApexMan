using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HPIndicator : MonoBehaviour
{
    private TextMeshProUGUI text;
    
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
        PlayerStatus player=PlayerStatus.instance;
        text.text = Mathf.Floor(player.getCurrentHpStat()) + "/" + Mathf.Floor(player.getMaxHpStat());
        
    }
}
