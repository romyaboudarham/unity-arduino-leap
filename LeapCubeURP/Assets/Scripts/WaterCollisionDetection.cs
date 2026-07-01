using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterCollisionDetection : MonoBehaviour
{
    public ParticleSystem waterParticleSystem;
    public int particleCollisionCountLimit = 200;
    public AudioSource successSound;
    public GameObject wateringCan;

    private int particleCollisionCount = 0;
    // Start is called before the first frame update
    void Start()
    {
        if (waterParticleSystem == null)
        {
            waterParticleSystem = GetComponent<ParticleSystem>();
        }
    }

    void OnParticleCollision(GameObject other)
    {
        if (particleCollisionCount >= particleCollisionCountLimit)
        {
            waterParticleSystem.Stop();
            wateringCan.SetActive(false);
            successSound.Play();

        }
        else
        {
            particleCollisionCount++;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
