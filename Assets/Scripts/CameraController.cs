using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraController : MonoBehaviour
{
    float pitch = 0;
    float yaw = 0; 
    float rotationSpeed = 0;
    Vector2 input;
    public ParticleSystem bulletParticleSystem;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        input = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        yaw += input.x;
        pitch += input.y;
        pitch = Mathf.Clamp(pitch, -35, 30);

        //transform.rotation = Quaternion.Euler(0, 0, 0) * Quaternion.Euler(pitch, yaw, 0f);
        transform.eulerAngles = new Vector3(-pitch, yaw, 0);

        if (Input.GetKeyDown("space"))
        {
            if (!bulletParticleSystem.IsAlive()) {
                bulletParticleSystem.transform.position = transform.position;
                bulletParticleSystem.transform.eulerAngles = transform.eulerAngles;
                bulletParticleSystem.Play();
            }
        }
        if (Input.GetKeyDown("r")) {
            SceneManager.LoadScene("SampleScene");
        }
    }
}
