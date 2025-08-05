using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy3WallDetecter : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject destroyer;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "SceneCube")
        {
            Instantiate(destroyer, gameObject.transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
