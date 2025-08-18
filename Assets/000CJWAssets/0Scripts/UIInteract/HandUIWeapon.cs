using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HandUIWeapon : MonoBehaviour
{
    public PlayerStatus.WeaponType weaponType;
    public WatchController.WatchType handLocation;
    private MeshFilter _renderer;
    
    // Start is called before the first frame update
    void Start()
    {
       
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateRenderer()
    {
     
        
        Mesh newMesh = PlayerStatus.instance.GetWeaponRender(handLocation, weaponType);
        if (newMesh != null)
        {
            
            if (_renderer != null)
            {
                _renderer.mesh = newMesh;
                ApplyDisplayOffset(PlayerStatus.instance.GetWeaponData(handLocation,weaponType));
            }
            else
            {
                _renderer=GetComponent<MeshFilter>();
               
                UpdateRenderer();
            }
        }
        else
        {
            
        }
    }
    
    public void ApplyDisplayOffset(WeaponData inputData) // 이제 호출되면 Playerstatus에서 가져와야함
    {
        RectTransform rectTransform = GetComponent<RectTransform>();
        
        rectTransform.localPosition = inputData.displayPosOffset;
        rectTransform.localRotation = inputData.displayRotOffset;
        rectTransform.localScale = inputData.displayScale;
      
    }

}
