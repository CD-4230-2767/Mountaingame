using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedSound : MonoBehaviour
{
    public AudioSource audioSpeed;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            audioSpeed.Play();
        }
    }
}