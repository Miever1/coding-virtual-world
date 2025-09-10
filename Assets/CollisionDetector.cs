using System;
using UnityEngine;

public class CollisionDetector : MonoBehaviour
{
    public AudioSource audioSource;
    public ParticleSystem destructionEffect;

    private ParticleSystem currentEffect;

    void OnTriggerEnter(Collider other)
    {
        audioSource.Play();

        if (currentEffect != null)
        {
            Destroy(currentEffect.gameObject);
        }

        currentEffect = Instantiate(destructionEffect, other.transform.position, other.transform.rotation);
        currentEffect.Play();

        Destroy(currentEffect.gameObject, 2f);
        Destroy(other.gameObject);
    }
}
