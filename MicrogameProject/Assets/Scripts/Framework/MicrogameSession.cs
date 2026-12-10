using System;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;
namespace MicrogameCourse.Framework
{
    public sealed class MicrogameSession : MonoBehaviour
    {
        private enum Phase { Ready, Playing, Results }
        [SerializeField] private MicrogameBehaviour game;
        [SerializeField] private MicrogameAlt altGame;
        [SerializeField] private GameObject readyPanel;
        [SerializeField] private GameObject resultsPanel;
        [SerializeField] private GameObject playArea;
        [SerializeField] private TextMeshProUGUI timerText;
        [SerializeField] private TextMeshProUGUI resultText;
        // [SerializeField] private TextMeshProUGUI scoreText;
        // [SerializeField] private TextMeshProUGUI HighScoreRC;
        // [SerializeField] private TextMeshProUGUI HighScoreClaw;
        // [SerializeField] private TextMeshProUGUI HighScoreSlot;
        // [SerializeField] private TextMeshProUGUI HighScoreRussian;
        // [SerializeField] private int PlushieScore;
        // [SerializeField] private int RussianScore;
        // [SerializeField] private int SlotScore;
        // [SerializeField] private int RCScore;
        [SerializeField, Min(1f)] private float durationSeconds = 1f;
        public bool Paused { get; set; }

        private Phase currentPhase;
        private float remainingSeconds;

        public static float Tickdown(float remainingSeconds, float deltaTime)
        {
            return MathF.Max(0f, remainingSeconds - deltaTime);
        }
        private void Awake()
        {
            currentPhase = Phase.Ready;
            readyPanel.SetActive(true);
            playArea.SetActive(false);
            resultsPanel.SetActive(false);
            timerText.text = string.Empty;  

        }

        public void StartGame()
        {
            if (currentPhase != Phase.Ready || game == null) return;

            remainingSeconds = durationSeconds;
            readyPanel.SetActive(false);
            playArea.SetActive(true);
            resultsPanel.SetActive(false);
            currentPhase = Phase.Playing;
            ShowTime();
            game.Begin(this);
            
        }

        private void Update()
        {
            if (currentPhase != Phase.Playing) return;
            remainingSeconds = Tickdown(remainingSeconds, Time.deltaTime);
            ShowTime();
            if (Paused)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
            if (remainingSeconds <= 0f) Finish(false);
        }

        public void Finish(bool won)
        {
            if (currentPhase != Phase.Playing) return;

            currentPhase = Phase.Results;
            game.End();
            playArea.SetActive(false);
            resultsPanel.SetActive(true);
            resultText.text = won ? "Winner!" : "Times Up!";
        }

        // public void UpdateRCHighscore(bool highscorerc)
        // {
        //     HighScoreRC.text = $"Highscore: {remainingSeconds}";
        // }

        // public void UpdateClawHighscore(bool highscoreclaw)
        // {
        //     HighScoreClaw.text = $"Highscore: {PlushieScore}";
        // }

        // public void UpdateSlotHighscore(bool highscoreSlot)
        // {
        //     HighScoreSlot.text = $"Highscore: {SlotScore}";
        // }

        // public void UpdateRouletteHighscore(bool highscoreRoulette)
        // {
        //     HighScoreRussian.text = $"Highscore: {RussianScore}";
        // }


        private void ShowTime()
        {
            timerText.text = $"Time : {remainingSeconds.ToString("F2")}";
        }
    }
}