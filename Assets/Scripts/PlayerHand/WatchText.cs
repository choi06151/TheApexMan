using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WatchText : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
            // 메인 카메라(플레이어 시점)를 향해 바라보게 함
            if (Camera.main != null)
            {
                Vector3 direction = transform.position - Camera.main.transform.position;
                transform.rotation = Quaternion.LookRotation(direction);
                
            }
        
    }
}
