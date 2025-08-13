using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisPlayWeaponInteract : MonoBehaviour
{

    private bool _CanInteract;
    private DissolveController _dissolve;
    public WeaponCreator weaponCreator;
    // Start is called before the first frame update
    void Start()
    {
        _dissolve=GetComponent<DissolveController>();
        _dissolve.OnEffect(3);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetInteract(bool isInteract)
    {
        _CanInteract = isInteract;
    }

    private void OnTriggerEnter(Collider other) 
    {
        
        
        if (_CanInteract)
        {
            if (other.CompareTag("LeftHand")&&HandStatusDetectScript.instance.IsGrabHand(true))
            {
                SoundManager.Instance.PlaySound(GameManager.instance.armoryWeaponDisappearSfx);//무기고 장착 해제 소리 
                _dissolve.OffEffect(1.5f);
                weaponCreator.RecognizedHand(true);
            }
            else if (other.CompareTag("RightHand")&&HandStatusDetectScript.instance.IsGrabHand(false))
            {
                SoundManager.Instance.PlaySound(GameManager.instance.armoryWeaponDisappearSfx);//무기고 장착 해제 소리 
                _dissolve.OffEffect(1.5f);
                weaponCreator.RecognizedHand(false);
            }
        }
        
        
    }

    private void OnTriggerExit(Collider other)
    {
        if (_CanInteract)
        {
            if (other.CompareTag("LeftHand")&&HandStatusDetectScript.instance.IsGrabHand(true))
            {
                SoundManager.Instance.PlaySound(GameManager.instance.armoryWeaponSetSfx);//무기고 장착소리 
                _dissolve.OnEffect(1.5f);
              
            }
            else if (other.CompareTag("RightHand")&&HandStatusDetectScript.instance.IsGrabHand(false))
            {
                SoundManager.Instance.PlaySound(GameManager.instance.armoryWeaponSetSfx);//무기고 장착소리 
                _dissolve.OnEffect(1.5f);
                
            }
        }
    }
   

}
