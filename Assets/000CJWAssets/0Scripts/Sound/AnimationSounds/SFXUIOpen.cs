using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXUIOpen : MonoBehaviour
{
    public AudioClip clip;

    public void PlaySFX()
    {
        AudioSource.PlayClipAtPoint(clip, transform.position);
    }
}
