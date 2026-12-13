using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ruby : MonoBehaviour {
    private float timer = 0;
    private float sinusMovement;
    bool isMoving;
    bool isWaiting;
    private bool isMovingSinus;
    bool finished = false;

    //movement data
    Vector3 startPosition;
    Vector3 movementVector;
    float seconds;
    float backAndForthTimer;
    int queueNextMovement;

    //when ruby has been hit: disable collider, play particle effect, line ruby up in front
    void OnParticleCollision(GameObject other) {
        RubyPatternManager rubyPatternManager = GameManager.instance.rubyPatternManager;
        GetComponent<Collider>().enabled = false;
        transform.parent.GetComponentInChildren<ParticleSystem>().transform.position = transform.position;
        transform.parent.GetComponentInChildren<ParticleSystem>().Play();
        transform.parent.GetComponentInChildren<AudioSource>().Play();
        StartCoroutine(FadeOutLight(2));
        other.GetComponent<ParticleSystem>().Clear();
        LineUpRubyInFront();
    }

    //lines up ruby in the corresponding position after it has been hit
    void LineUpRubyInFront() {
        RubyPatternManager rubyPatternManager = GameManager.instance.rubyPatternManager;

        //transform.position = rubyPatternManager.positionsOfHitRubies[rubyPatternManager.currentRubyNum].position;
        movementVector = Vector3.zero;
        startPosition = rubyPatternManager.linedUpRubies[rubyPatternManager.currentRubyNum].position;
        transform.localScale = Vector3.one * 0.5f;

        timer = 0;
        isWaiting = false;
        isMovingSinus = false;
        isMoving = true;
        seconds = 1;
        backAndForthTimer = -1;
        movementVector = Vector3.up * 2;

        //raises hitRubiesCount to display a score at the end
        rubyPatternManager.hitRubiesCount++;

        //raises currentRubyNum (if it hasn't been raised already)
        if (!finished) {
            rubyPatternManager.currentRubyNum++;
            GameManager.instance.rubyPatternManager.MovementFinished(queueNextMovement);
            finished = true;
        }
    }

    //fades out light over time after ruby has been hit
    IEnumerator FadeOutLight(int seconds) {
        float startIntensity = gameObject.GetComponentInChildren<Light>().intensity;
        for (int i = 0; i < 60; i++) {
            gameObject.GetComponentInChildren<Light>().intensity -= startIntensity / 60;
            yield return new WaitForSeconds(seconds / 60);
        }
        gameObject.GetComponentInChildren<Light>().enabled = false;
    }

    //set up data for movement of the ruby
    public void StartMovement(Vector3 startPosition, Vector3 movementVector, float seconds, float backAndForthTimer, int queueNextMovement, bool isMovingSinus = false) {
        this.startPosition = startPosition;
        this.movementVector = movementVector;
        this.seconds = seconds;
        this.backAndForthTimer = backAndForthTimer;
        this.queueNextMovement = queueNextMovement;
        if (isMovingSinus) this.isMovingSinus = true;
        else isMoving = true;
        timer = 0;
    }

    void Update() {
        if (isMovingSinus) { //sinus movement (for jumping up and down in a sinus motion)
            timer += Time.deltaTime;
            MoveRubySinus();
        } else if (isMoving) { //default movement
            timer += Time.deltaTime;
            MoveRuby();
        } else if (isWaiting) { //waits 1 seconds before starting to move back to the original position
            timer += Time.deltaTime;
            if (timer >= backAndForthTimer) {
                timer = 0;
                isWaiting = false;
                StartMovement(transform.position, -movementVector, seconds, -1, queueNextMovement);
            }
        }
    }

    void MoveRuby() {
        //lerping between position and destination and assigning the position to our current position
        transform.position = Vector3.Lerp(startPosition, startPosition + movementVector, Mathf.SmoothStep(0, 1, timer * (1 / seconds)));

        //stops the movement after set seconds have passed
        if (timer * (1 / seconds) >= 1) {
            //if backAndForthTimer is set, then another timer starts which moves the ruby back to its original position
            if (backAndForthTimer >= 0) {
                isMoving = false;
                isWaiting = true;
                timer = 0;
            } else {
                //else the ruby is finished and it sends a signal back to rubyPatternManager
                isMoving = false;
                //raises currentRubyNum at the end (if it hasn't been raised already)
                if (!finished) {
                    GameManager.instance.rubyPatternManager.currentRubyNum++;
                    GameManager.instance.rubyPatternManager.MovementFinished(queueNextMovement);
                    finished = true;
                }
            }
        }
    }

    void MoveRubySinus() {
        //transforming position based on startPosition + sinus function over time
        sinusMovement += Mathf.PI * Time.deltaTime * (1 / seconds);
        sinusMovement = sinusMovement % (Mathf.PI);
        transform.position = startPosition + Vector3.up * Mathf.Sin(sinusMovement) * movementVector.y;

        //stops the movement after set seconds have passed
        if (timer * (1 / seconds) >= 1) {
            transform.position = startPosition;
            isMovingSinus = false;
            //raises currentRubyNum at the end (if it hasn't been raised already)
            if (!finished) {
                GameManager.instance.rubyPatternManager.currentRubyNum++;
                GameManager.instance.rubyPatternManager.MovementFinished(queueNextMovement);
                finished = true;
            }
        }
    }

    void StopMoving() { //stops all timers
        isMoving = false;
        isWaiting = false;
        isMovingSinus = false;
    }

    public void Reset() { //resets everything back to its original state
        GetComponent<Collider>().enabled = true;
        transform.localScale = Vector3.one;
        sinusMovement = 0;
        finished = false;
        timer = 0;
    }
}

