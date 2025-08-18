using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HandUIAttackStat : MonoBehaviour
{
    public PlayerStatus.WeaponType textType;
    public WatchController.WatchType handLocation;
    public TextMeshProUGUI text;
    
    // Start is called before the first frame update
    void Start()
    {
        
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateText()
    {
        
        text.text="Attack:"+PlayerStatus.instance.GetCaledDamage(handLocation, textType);
    }
}
