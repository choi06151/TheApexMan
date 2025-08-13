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
        if (Camera.main == null) return;

        Vector3 dirToCamera = transform.position - Camera.main.transform.position;

        // LookRotation with upward direction
        transform.rotation = Quaternion.LookRotation(dirToCamera, Vector3.up);
    }

}
