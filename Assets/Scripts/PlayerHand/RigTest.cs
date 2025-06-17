using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RigTest : MonoBehaviour
{
    public static RigTest instance { get; private set; }
    public TMPro.TextMeshProUGUI debugText;
    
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


    public void callDebug(string msg)
    {
        debugText.text = msg;
    }
}