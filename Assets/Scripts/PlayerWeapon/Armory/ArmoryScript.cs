using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmoryScript : MonoBehaviour
{
    public static ArmoryScript instance { get; private set; }
    
    
    [Header("롱소드 계열")]
    public List<WeaponData> longSwords;      

    [Header("숏소드 계열")]
    public List<WeaponData> shortSwords;

    [Header("투척물 계열")]
    public List<WeaponData> throwObjects;
    
    
    
    private void Awake()
    {

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }


        instance = this;

        DontDestroyOnLoad(gameObject);
    }
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}