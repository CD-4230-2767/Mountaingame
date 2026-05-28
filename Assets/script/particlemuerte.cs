using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopParticleOnTouch : MonoBehaviour
{
    public ParticleSystem effect; // asignas aquí las partículas

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Trampa") || other.CompareTag("Trapa"))
        {
            if (effect != null)
            {
                effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }
}