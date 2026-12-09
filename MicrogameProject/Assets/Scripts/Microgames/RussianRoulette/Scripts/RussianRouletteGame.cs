using MicrogameCourse.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace MicrogameCourse.Microgames
{

public class RussianRouletteGame : MicrogameBehaviour
{
    [SerializeField] private RectTransform playArea;
    
    [SerializeField] private TextMeshProUGUI progressText;
    public int pointsRemaining = 1;
    public int pointsLeft;
    public GameObject gameUI;
    public GameObject GameSpace;
    public int Streak;

    public RussianRouletteControl RouletteControl;
    public HighscoresScript highscoresScript;

    public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            pointsLeft = pointsRemaining;
            RouletteControl.GameStart();
            gameUI.SetActive(true); 
            GameSpace.SetActive(true); 
        }

    public void WinGame()
        {
            if (!isRunning) return;
            Win();
            gameUI.SetActive(false);
            highscoresScript.RussianStreak += 1;
        }

    public void LoseGame()
        {
            if (!isRunning) return;

            pointsLeft --;
            Lose();
            gameUI.SetActive(false);
            highscoresScript.RussianStreak = 0;
        }      
    }
}
