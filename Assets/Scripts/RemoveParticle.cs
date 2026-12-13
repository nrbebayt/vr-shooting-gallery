using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RemoveParticle : MonoBehaviour
{
    //remove particle on collision
    void OnParticleCollision(GameObject other)
    {
        other.GetComponent<ParticleSystem>().Clear();
    }
}
