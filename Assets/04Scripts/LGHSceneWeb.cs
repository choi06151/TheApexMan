using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LGHSceneWeb : MonoBehaviour
{
    private void Awake()
    {
        PoolManager.Instance.Initialize();

        PoolManager.Instance.CreatePool("Paring", size: 3);
    }
}
