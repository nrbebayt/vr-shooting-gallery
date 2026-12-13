using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static GameManager instance;
    public RubyPatternManager rubyPatternManager;

    public GameObject startGameUI;
    public GameObject lostGameUI;
    public GameObject wonGameUI;
    public GameObject slingShotAmmoUI;

    public GameObject lefthand;
    public GameObject rightHand;
    public GameObject slingShot;

    private void Awake() {
        if (instance == null) {
            instance = this;
        }
    }
}
