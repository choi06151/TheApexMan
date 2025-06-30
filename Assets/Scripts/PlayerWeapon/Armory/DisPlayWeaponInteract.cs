using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisPlayWeaponInteract : MonoBehaviour
{

    private bool _CanInteract;
    private bool _isLeft;
    private List<Transform> fingersInRange = new List<Transform>();

    public WeaponCreator weaponCreator;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerFinger"))
        {
            if (!fingersInRange.Contains(other.transform))
                fingersInRange.Add(other.transform);

            if (fingersInRange.Count == 5)  //손이 전부다 들어왔을때
            {
                weaponCreator.RecognizedHand(_isLeft);
            }
        }
        else if(other.CompareTag("RightHand"))
        {
            _isLeft = false;
        }
        else if (other.CompareTag("LeftHand"))
        {
            _isLeft = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("PlayerFinger"))
        {
            if (fingersInRange.Contains(other.transform))
                fingersInRange.Remove(other.transform);

            if (fingersInRange.Count == 0)
            {
                
            }
        }
    }

}
