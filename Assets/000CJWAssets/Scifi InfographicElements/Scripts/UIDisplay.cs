using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIDisplay : MonoBehaviour
{
    public GameObject[] ui;
    int i = 0;
    void Start()
    {
        StartCoroutine("Show");
    }

    IEnumerator Show()
    {
        ui[i].SetActive(true);
        i++;
        yield return new WaitForSecondsRealtime(2); //Wait 1 second
        if(i< ui.Length)
        {
            StartCoroutine("Show");
        }
        
    }
}
