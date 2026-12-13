using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;

public class RubyPatternManager : MonoBehaviour {
    public List<Ruby> rubies;
    public List<Vector3> rubyPositionsBackup;
    public Transform[] linedUpRubies;
    List<MovementData> movementDataList;

    int currentMovementNumber = 0;
    public int currentRubyNum = 0;
    public int hitRubiesCount = 0;
    float timerBetweenRubies = -1;
    bool randomize = false;

    void Start() { //create a backup of ruby positions
        foreach (Ruby r in rubies) {
            rubyPositionsBackup.Add(r.transform.position);
        }

        GameManager.instance.slingShot.SetActive(false);
    }

    void ResetGame() { //resets everything to its original state
        for (int i = 0; i < rubies.Count; i++) {
            rubies[i].transform.position = rubyPositionsBackup[i];
            rubies[i].Reset();
        }

        currentMovementNumber = 0;
        timerBetweenRubies = -1;
        currentRubyNum = 0;
        hitRubiesCount = 0;

        GameManager.instance.slingShot.GetComponentInChildren<Slingshot>().Reset();
    }

    public void SetRandomAndStart() { //when random button clicked: randomize = true
        randomize = true;
        SetupAndPlayGame();
    }

    public void SetClassicAndStart() { //when classic button clicked: randomize = false
        randomize = false;
        SetupAndPlayGame();
    }

    void SetupAndPlayGame() {
        ResetGame();

        //active slingshot
        GameManager.instance.slingShot.SetActive(true);

        //disable XRInteractor Line Visual
        GameManager.instance.lefthand.GetComponent<XRInteractorLineVisual>().enabled = false;
        GameManager.instance.rightHand.GetComponent<XRInteractorLineVisual>().enabled = false;

        //deactivate ui
        GameManager.instance.startGameUI.gameObject.SetActive(false);
        GameManager.instance.lostGameUI.gameObject.SetActive(false);
        GameManager.instance.wonGameUI.gameObject.SetActive(false);

        //set up movement data
        movementDataList = new List<MovementData>() {
            new MovementData(0, new Vector3(0, 2, 0), 0.5f, 2),
            new MovementData(1, new Vector3(8, 0, 0), 0.75f, 2),
            new MovementData(2, new Vector3(-8, 0, 0), 0.75f, 2),
            new MovementData(3, new Vector3(0, 4, 0), 2f, -1, true),
            new MovementData(
                new List<int>(){4, 5}, 
                new List<Vector3>(){new Vector3(8, 0, 0), new Vector3(-8, 0, 0)}, 
                0.75f, 3f),
            new MovementData(
                new List<int>(){6, 7},
                new List<Vector3>(){new Vector3(-25, 0, 0),new Vector3(-25, 0, 0)}, 
                10f),
            new MovementData(
                new List<int>(){8, 9}, 
                new List<Vector3>(){new Vector3(25, 0, 0), new Vector3(25, 0, 0)}, 
                10f),
        };

        //shuffle movement data if randomize is on
        if (randomize) {
            ShuffleMovementData(movementDataList);
        }

        //start movement of the first ruby
        //PlayNextRuby();
        timerBetweenRubies = 0;
    }

    void ShuffleMovementData(List<MovementData> list) {
        for (int i = 0; i < list.Count; i++) {
            MovementData temp = list[i];
            int randomIndex = Random.Range(0, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    void PlayNextRuby() {
        MovementData currentMovementData = movementDataList[currentMovementNumber];

        //get all values from currentMovementData
        List<int> rubyIndices = currentMovementData.rubyIndices;
        List<Vector3> movementVectors = currentMovementData.movementVectors;
        float seconds = currentMovementData.seconds;
        float backAndForthTimer = currentMovementData.backAndForthTimer;
        bool isMovingSinus = currentMovementData.isMovingSinus;

        //pass movementData to ruby (for loop because some of the movement data moves 2 rubies at the same time)
        for (int i = 0; i < rubyIndices.Count; i++) {
            rubies[rubyIndices[i]].StartMovement(
                rubies[rubyIndices[i]].transform.position, 
                movementVectors[i], 
                seconds, backAndForthTimer, 
                currentMovementNumber+1, 
                isMovingSinus);
        }
    }

    //a ruby calls this function when its movement is finished (or when it has been hit)
    public void MovementFinished(int nextMovement) {
        //starts a one second timer if the next movement is valid
        if (currentMovementNumber != nextMovement && currentMovementNumber < movementDataList.Count-1) {
            currentMovementNumber = nextMovement;
            timerBetweenRubies = 0;
        }
        if (currentRubyNum >= 10) {
            //game is finished when we're past the last movement
            GameFinished();
        }
    }

    void Update() {
        //one second timer between each movement pattern
        if (timerBetweenRubies > -1) {
            WaitSecondsThenPlayNextRuby(1);
        }
    }

    void WaitSecondsThenPlayNextRuby(float seconds) {
        //plays the next movement pattern after one second has passed
        timerBetweenRubies += Time.deltaTime;
        if(timerBetweenRubies >= seconds) {
            timerBetweenRubies = -1;
            PlayNextRuby();
        }
    }

    public void GameFinished() {
        //display "LostGameUI" or "WonGameUI" depending on score
        if (hitRubiesCount < 10) {
            GameManager.instance.lostGameUI.SetActive(true);
            GameManager.instance.lostGameUI.GetComponentInChildren<Text>().text =
                "Too bad! You've hit " + hitRubiesCount + " out of 10 rubies! \nPlay again?";
        } else GameManager.instance.wonGameUI.SetActive(true);

        //disable slingshot
        GameManager.instance.slingShot.SetActive(false);

        //enable XRInteractor Line Visual
        GameManager.instance.lefthand.GetComponent<XRInteractorLineVisual>().enabled = true;
        GameManager.instance.rightHand.GetComponent<XRInteractorLineVisual>().enabled = true;
    }
}
