using System;
using Quantum;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Starter
{
    /// <summary>
    /// Multiplayer Play Mode command sent by the main Editor after it connects.
    /// Virtual Players that receive it open the same example scene and join the same room.
    /// </summary>
    [Serializable]
    public class MppmJoinCommand : QuantumMppmCommand
    {
        public string RoomName;
        public string Region;
        public int SceneIndex;

        public override void Execute()
        {
            if (Application.isPlaying == false)
                return;

            var gameMenu = UnityEngine.Object.FindAnyObjectByType<UIGameMenu>();
            if (gameMenu != null && gameMenu.CanJoinSession == false)
                return; // Virtual Player is already in a game

            if (SceneManager.GetActiveScene().buildIndex == SceneIndex)
            {
                JoinSession();
                return;
            }

            // Virtual Player is in a different scene (e.g. main menu), load the same example first
            SceneManager.sceneLoaded += OnSceneLoaded;
            SceneManager.LoadScene(SceneIndex);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            JoinSession();
        }

        private void JoinSession()
        {
            var gameMenu = UnityEngine.Object.FindAnyObjectByType<UIGameMenu>();
            if (gameMenu != null)
            {
                gameMenu.JoinSession(RoomName, Region);
            }
        }
    }
}
