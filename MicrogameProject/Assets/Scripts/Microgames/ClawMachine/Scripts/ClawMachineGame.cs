using MicrogameCourse.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace MicrogameCourse.Microgames
{

public class ClawMachineGame : MicrogameBehaviour
{
    [SerializeField] private RectTransform playArea;
    public GameObject ClawButtons2D;
    public GameObject ClawButtons3D;
    public GameObject PlushieSingle;
    public GameObject PlushiePair;
    public GameObject PlushieTriple;
    public GameObject BigPlushie;
    public GameObject LegendaryPlushie;
    public GameObject PlayArea;
    public GameObject PlayArea3D;
    [SerializeField] private TextMeshProUGUI progressText;
    public int pointsRemaining;
    public bool ClawMachine3D = false;
    public ClawControl clawControl;
    public ClawControl3D clawControl3D;
    public PlushieSpawner plushieSpawner;
    public HighscoresScript highscoresScript;
    

    public int pointsLeft;

    public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            pointsLeft = pointsRemaining;
            clawControl.GameOn = true;
            clawControl3D.GameOn = true;
            plushieSpawner.GameOn = true;
            UpdateProgress();  
        }
    
    public void Game3DOn()
        {
            ClawMachine3D = true;
            clawControl3D.GameOn = true;
            plushieSpawner.GameOn = true;
            ClawButtons3D.SetActive(true);
            PlayArea.SetActive(false);
            PlayArea3D.SetActive(true);
        }
    
    public void Game2DOn()
        {
            ClawMachine3D = false;
            clawControl.GameOn = true;
            plushieSpawner.GameOn = true;
            ClawButtons2D.SetActive(true);
            PlayArea.SetActive(true);
            PlayArea3D.SetActive(false);
        }

    public void tokensLeft()
        {
            if (!isRunning) return;

            pointsLeft--;
            UpdateProgress();

            if (pointsLeft >= highscoresScript.HighscoreClaw)
            {
                highscoresScript.HighscoreClaw = pointsLeft;
                highscoresScript.UpdateClaw();
            }
        }
        
    public void UpdateProgress()
        {
            progressText.text = $"Plushie Score: {pointsLeft}";
        }

}
}