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
    public int pointsRemaining = 5;
    public int pointsLeft;
    public int HighScore;
    public SwitchDown SwitchDown;

    public SlotMachine SlotMachine;

    public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            pointsLeft = pointsRemaining;
            SlotMachine.GameOn = true;
            SwitchDown.GameOn();
            HighScore = Random.Range(0, 10000);
            UpdateProgress();
            Debug.Log("MicrogameBehaviourStarted");
            
        }

    public void tokensLeft()
        {
            if (!isRunning) return;

            pointsLeft--;
            UpdateProgress();

            if (pointsLeft <= 0)
            Win();
        }
        
    public void UpdateProgress()
        {
            highscoreText.text = $"HIGHSCORE:{HighScore}";
            progressText.text = $"SCORE: {pointsLeft}";
        }

}
}
