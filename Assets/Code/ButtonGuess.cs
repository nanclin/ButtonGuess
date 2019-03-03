using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameMachine;
using System;
using Random = UnityEngine.Random;
using UnityEngine.UI;

namespace ButtonGuess {
    public class ButtonGuess : GameBase {

        enum LevelSpot {
            Empty,
            Barrier,
            Goal,
        }

        [SerializeField] private Text MovesText;

        private Action[] Actions = new Action[3];
        private List<Action> AssignedActions = new List<Action>();
        private int Moves;
        private bool GoalReached;
        private bool IsGameOver;
        private bool IsLevelComplete;

        private int Level = 1;
        private int Position;
        private LevelSpot[] LevelMap = new LevelSpot[] {
            LevelSpot.Empty,
            LevelSpot.Empty,
            LevelSpot.Barrier,
            LevelSpot.Goal,
        };

        void Start() {

            Actions[0] = Move;
            Actions[1] = Jump;
            Actions[2] = Explode;

            Init();
        }

        private void Init() {
            Debug.Log("new game");

            // reset values
            GoalReached = false;
            IsGameOver = false;
            IsLevelComplete = false;
            Position = 0;
            Moves = 5;
            MovesText.text = string.Format("Moves: {0}", Moves);

            // reset actions
            Random.InitState(Level);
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
            if (IsGameOver) return;
            if (IsLevelComplete) return;

            Moves--;
            MovesText.text = string.Format("Moves: {0}", Moves);

            AssignedActions[keyId - 1]();

            if (Moves <= 0 && !GoalReached)
                GameOver();
        }

        private void Move() {
            Debug.Log("Move");

            if (Position + 1 >= LevelMap.Length) {
                Debug.Log("Moved over the edge!");
                GameOver();
                return;
            }

            LevelSpot nextLevelSpot = LevelMap[Position + 1];
            if (nextLevelSpot == LevelSpot.Empty || nextLevelSpot == LevelSpot.Goal) {
                Position++;
                Debug.Log("Move successful");
            } else if (nextLevelSpot == LevelSpot.Barrier) {
                Debug.Log("Moved into barrier!");
            }
        }

        private void Jump() {
            Debug.Log("Jump");

            if (Position + 1 >= LevelMap.Length) {
                Debug.Log("Jumped over the edge!");
                GameOver();
                return;
            }

            LevelSpot nextLevelSpot = LevelMap[Position + 1];
            if (nextLevelSpot == LevelSpot.Barrier) {
                Debug.Log("Jumped over barried");
            } else {
                Debug.Log("Jumped needlesly");
            }
            Position++;
        }

        private void Explode() {
            Debug.Log("Explode");

            LevelSpot levelSpot = LevelMap[Position];
            if (levelSpot == LevelSpot.Goal) {
                Debug.Log("Exploded on right spot!");
                LevelComplete();
            } else {
                Debug.Log("Exploded on wrong spot!");
                GameOver();
            }
        }

        private void LevelComplete() {
            Debug.Log("Level complete!");
            IsLevelComplete = true;
            MovesText.text += "\nLEVEL " + 1 + " COMPLETE!";
        }

        private void GameOver() {
            Debug.Log("Game Over!");
            IsGameOver = true;
            MovesText.text += "\nGAME OVER!";
        }
    }

}