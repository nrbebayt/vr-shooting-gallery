using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spin : MonoBehaviour
{
    public float degreesPerSecond; 

    void Update()
    {
        transform.Rotate(Vector3.up, degreesPerSecond *Time.deltaTime);
    }
}
