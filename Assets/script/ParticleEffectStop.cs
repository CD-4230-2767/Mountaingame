using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleEffectStop : MonoBehaviour
{
    public ParticleSystem EffectObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EffectObject.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
