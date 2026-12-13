using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Slingshot : MonoBehaviour
{
    LineRenderer lr;
    public Transform leftPoint;
    public Transform rightPoint;
    public Transform middlePoint;

    public Transform leftHand;
    public Transform altFirePosition;
    public ParticleSystem projectileParticleSystem;

    bool pullingSlingshot;
    bool altPullingSlingshot;

    Vector3 middlePos;

    int ammo = 15;
    public GameObject slingShotAmmoUI;
    public float timer = -1;

    void Start()
    {
        lr = GetComponent<LineRenderer>();
        lr.SetVertexCount(3);

        slingShotAmmoUI.GetComponentInChildren<Text>().text = "Ammo: " + ammo;
    }

    void Update()
    {
        //a short buffer that stops the player from wasting a shot as soon as the game starts
        if(timer > -1) {
            timer += Time.deltaTime;
            if(timer >= 0.5f) {
                timer =- 1;
            }
            else return;
        }


        middlePos = middlePoint.position;

        //shoot projectile in angle between middlePos and lefthand position when left trigger is pressed and released
        if (Input.GetButton("XRI_Left_TriggerButton" ) && !projectileParticleSystem.IsAlive()) { //press
            if(ammo>0) leftHand.GetComponentInChildren<SpriteRenderer>().enabled = true;
            middlePos = leftHand.position;
            pullingSlingshot = true;
        } else if (pullingSlingshot == true) { //release
            projectileParticleSystem.transform.position = leftHand.position;
            projectileParticleSystem.transform.LookAt(middlePoint.position);
            pullingSlingshot = false;
            if (!projectileParticleSystem.IsAlive()) {
                Shoot();
            }
        }
        //shoot projectile towards slingshot rotation when right trigger is pressed and released
        else if (Input.GetButton("XRI_Right_TriggerButton") && !projectileParticleSystem.IsAlive()) { //press
            if(ammo>0) altFirePosition.GetComponent<SpriteRenderer>().enabled = true;
            middlePos = altFirePosition.position;
            altPullingSlingshot = true;
        } else if (altPullingSlingshot == true) { //release
            projectileParticleSystem.transform.position = middlePoint.position - transform.right*0.25f;
            projectileParticleSystem.transform.LookAt(middlePoint.position);
            altPullingSlingshot = false;
            if (!projectileParticleSystem.IsAlive()) {
                Shoot();
            }
        }

        //reload scene when "r" is pressed
        if (Input.GetKeyDown("r")) {
            SceneManager.LoadScene("SampleScene");
        }

        //draw line between left, middle and right point
        lr.SetPositions(new Vector3[] { leftPoint.position, middlePos, rightPoint.position });
    }

    void Shoot() {
        if (ammo <= 0) return;
        else {
            projectileParticleSystem.Play();
            leftHand.GetComponentInChildren<SpriteRenderer>().enabled = false;
            altFirePosition.GetComponent<SpriteRenderer>().enabled = false;
            ammo--;
            slingShotAmmoUI.GetComponentInChildren<Text>().text = "Ammo: " + ammo;
        }
    }

    void DecreaseAmmo() {
        if (ammo > 0) ammo--;
        slingShotAmmoUI.GetComponentInChildren<Text>().text = "Ammo: " + ammo;
    }

    public void Reset() {
        timer = 0;
        ammo = 15;
        slingShotAmmoUI.GetComponentInChildren<Text>().text = "Ammo: " + ammo;
    }
}
