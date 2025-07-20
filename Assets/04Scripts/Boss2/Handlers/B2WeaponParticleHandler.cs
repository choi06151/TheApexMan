using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class B2WeaponParticleHandler : MonoBehaviour
{
    private ParticleSystem _topParticle;
    private ParticleSystem _lowParticle;
    public void Initialize(ParticleSystem topParticle, ParticleSystem lowParticle)
    {
        _topParticle = topParticle;
        _lowParticle = lowParticle;

        PauseParticle();
    }

    public void ResumeParticle()
    {
        _topParticle.Play();
        _lowParticle.Play();
    }

    public void PauseParticle()
    {
        _topParticle.Stop();
        _lowParticle.Stop();
    }
}
