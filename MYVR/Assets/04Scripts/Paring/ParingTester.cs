using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParingTester : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            //ParingMaker.instance.SpawnSwordParing(2, gameObject,0);
            
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            //ParingMaker.instance.SpawnBulletParing(2, gameObject);
            
        }
    }
}
