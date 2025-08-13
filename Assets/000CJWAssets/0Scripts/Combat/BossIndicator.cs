using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class BossIndicator : MonoBehaviour
{
    public IHealthable Ihealthable;
    // Start is called before the first frame update
    void Start()
    {
        Ihealthable=gameObject.GetComponentInChildren<IHealthable>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHP();
    }

    public void UpdateHP()
    {
        
        if(Ihealthable!=null)
            GameManager.instance.enemyHpBar.fillAmount = Ihealthable.CurHealth/500;
        if (Ihealthable.CurHealth <= 0)
        {
            GameManager.instance.OnBossDefeated();
        }
    }
    
    void OnDestroy()
    {
        
    }
}
