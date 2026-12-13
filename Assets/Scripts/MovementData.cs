using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementData{
    public List<int> rubyIndices;
    public List<Vector3> movementVectors;
    public float seconds;
    public float backAndForthTimer;
    public bool isMovingSinus;

    public MovementData(List<int> rubyIndices, List<Vector3> movementVectors, float seconds, float backAndForthTimer = -1, bool isMovingSinus = false) {
        this.rubyIndices = rubyIndices;
        this.movementVectors = movementVectors;
        this.seconds = seconds;
        this.backAndForthTimer = backAndForthTimer;
        this.isMovingSinus = isMovingSinus;
    }

    public MovementData(int rubyIndex, Vector3 movementVector, float seconds, float backAndForthTimer = -1, bool isMovingSinus = false) {
        this.rubyIndices = new List<int>() { rubyIndex };
        this.movementVectors = new List<Vector3>() {movementVector};
        this.seconds = seconds;
        this.backAndForthTimer = backAndForthTimer;
        this.isMovingSinus = isMovingSinus;
    }
}
