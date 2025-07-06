using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HandUIWeapon : MonoBehaviour
{
    public PlayerStatus.WeaponType weaponType;
    public WatchController.WatchType handLocation;
    private MeshRenderer renderer;
    
    // Start is called before the first frame update
    void Start()
    {
        renderer=GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateRenderer()
    {
        renderer.material = PlayerStatus.instance.GetWeaponRender(handLocation, weaponType);
    }
}
