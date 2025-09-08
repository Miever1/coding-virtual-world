using System;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public AudioSource audioSource;

    void OnTriggerEnter(Collider other)
    {
        audioSource.Play();
        Destroy(other.gameObject);
    }
}
