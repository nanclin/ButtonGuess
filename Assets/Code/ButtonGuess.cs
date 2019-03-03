using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameMachine;
using System;
using Random = UnityEngine.Random;
using UnityEngine.UI;

namespace ButtonGuess {
    public class ButtonGuess : GameBase {

        [SerializeField] private GameObject Person;
        [SerializeField] private Text MovesText;

        private Action[] Actions = new Action[3];
        private List<Action> AssignedActions = new List<Action>();
        private int Moves;
        private bool GoalReached;
        private bool IsGameOver;

        void Start() {

            Actions[0] = Move;
            Actions[1] = Jump;
            Actions[2] = Explode;

            Init();
        }

        private void Init() {
            Debug.Log("new game");

            Moves = 5;
            MovesText.text = string.Format("Moves: {0}", Moves);

            GoalReached = false;
            IsGameOver = false;

            AssignedActions.Clear();
            foreach (var item in Actions) {
                int r = Random.Range(0, AssignedActions.Count + 1);
                AssignedActions.Insert(r, item);
            }
        }

        void Update() {
            if (Input.GetKeyDown(KeyCode.Space)) {
                Init();
            }

            if (Input.GetKeyDown(KeyCode.Alpha1)) {
                Debug.Log("1");
                TakeAction(1);
            }
            if (Input.GetKeyDown(KeyCode.Alpha2)) {
                Debug.Log("2");
                TakeAction(2);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3)) {
                Debug.Log("3");
                TakeAction(3);
            }
        }

        private void TakeAction(int keyId) {
            if (IsGameOver)
                return;

            Moves--;
            MovesText.text = string.Format("Moves: {0}", Moves);

            AssignedActions[keyId - 1]();

            if (Moves == 0 && !GoalReached)
                GameOver();
        }

        private void Move() {
            Debug.Log("Move");
        }

        private void Jump() {
            Debug.Log("Jump");
        }

        private void Explode() {
            Debug.Log("Explode");
        }

        private void GameOver() {
            Debug.Log("Game Over!");
            IsGameOver = true;
            MovesText.text += "\nGAME OVER!";
        }
    }

}