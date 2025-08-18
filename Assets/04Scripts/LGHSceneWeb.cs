using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LGHSceneWeb : MonoBehaviour
{
    [SerializeField] private Transform _player;
    private void Awake()
    {
        PoolManager.Instance.Initialize();
        SoundController.Instance.Initialize(_player);

        PoolManager.Instance.CreatePool("Paring", size: 3);
    }
}
