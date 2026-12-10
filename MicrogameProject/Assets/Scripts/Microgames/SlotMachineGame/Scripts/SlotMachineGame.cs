using MicrogameCourse.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace MicrogameCourse.Microgames
{

public class SlotMachineGame : MicrogameBehaviour
{
    [SerializeField] private RectTransform playArea;

    [SerializeField] private TextMeshProUGUI progressText;
    [SerializeField] private TextMeshProUGUI highscoreText;
    public int pointsRemaining;
    public int pointsLeft;
    public int HighScore;
    public SwitchDown SwitchDown;
    public ScoreWeighting scoreWeighting;
    public HighscoresScript highscoresScript;

    public SlotMachine SlotMachine;

    public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            pointsLeft = pointsRemaining;
            SlotMachine.GameOn = true;
            SwitchDown.GameOn();
            HighScore = Random.Range(0, 1000);
            UpdateProgress();
            Debug.Log("MicrogameBehaviourStarted");
            //Session.Paused = true;
        }
    

    public void tokensLeft()
        {
            // if (!isRunning) return;

            // pointsLeft--;
            // UpdateProgress();

            // if (pointsLeft >= HighScore)
            // {
            //     Win();
            // }

        }
        
    public void UpdateProgress()
        {
            pointsRemaining = HighScore;
            highscoreText.text = $"HIGHSCORE:{HighScore}";
            progressText.text = $"SCORE: {pointsLeft}";
        }

    public void Update()
        {
            pointsLeft = scoreWeighting.ResultScore;
            if (!isRunning) return;
            UpdateProgress();

            if (pointsLeft >= HighScore)
            {
                Win();
            }
            if (pointsLeft > highscoresScript.currentSlot)
            {
                highscoresScript.currentSlot = pointsLeft;
                highscoresScript.UpdateSlot();
            }
        }
    

}
}
