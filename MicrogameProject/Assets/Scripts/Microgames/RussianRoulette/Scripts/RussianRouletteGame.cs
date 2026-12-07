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

    public RussianRouletteControl RouletteControl;

    public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            pointsLeft = pointsRemaining;
            RouletteControl.GameStart();   
        }

    public void WinGame()
        {
            if (!isRunning) return;

            pointsLeft--;

            if (pointsLeft <= 0)
            Win();
        }

    public void LoseGame()
        {
            if (!isRunning) return;

            pointsLeft --;
            Lose();
        }      
    }
}
