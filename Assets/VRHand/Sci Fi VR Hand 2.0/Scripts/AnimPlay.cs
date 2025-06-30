using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimPlay : MonoBehaviour
{
    public Animator L_Hand; // SciFi VR Hand 2.0 Animator
    public Animator R_Hand; // SciFi VR Hand 2.0 Animator


    void Update()
    {
        if (OVRInput.GetDown(OVRInput.RawButton.A))
        {
            L_Hand.Play("Blade Out");
            R_Hand.Play("Blade Out");

        }

        if (OVRInput.GetUp(OVRInput.RawButton.A))
        {
            L_Hand.Play("Blade In");
            R_Hand.Play("Blade In");

        }

        if (OVRInput.GetDown(OVRInput.RawButton.B))
        {
            L_Hand.Play("Laser Out");
            R_Hand.Play("Laser Out");
        }

        if (OVRInput.GetUp(OVRInput.RawButton.B))
        {
            L_Hand.Play("Laser In");
            R_Hand.Play("Laser In");
        }
        
        if(OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger))
        {
            L_Hand.Play("Grab");
        }
        
        if (OVRInput.GetUp(OVRInput.Button.PrimaryHandTrigger))
        {
            L_Hand.Play("Idel");
        }

        if (OVRInput.GetDown(OVRInput.Button.SecondaryHandTrigger))
        {
            R_Hand.Play("Grab");
        }

        if (OVRInput.GetUp(OVRInput.Button.SecondaryHandTrigger))
        {
            R_Hand.Play("Idel");
        }
    }
}
