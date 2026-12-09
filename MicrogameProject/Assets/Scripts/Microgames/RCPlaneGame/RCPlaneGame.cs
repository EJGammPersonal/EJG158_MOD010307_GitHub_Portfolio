using MicrogameCourse.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace MicrogameCourse.Microgames
{

public class RCPlaneGame : MicrogameBehaviour
{
    [SerializeField] private RectTransform playArea;
    public GameObject RingLow;
    public GameObject RingMid;
    public GameObject RingHigh;
    [SerializeField] private TextMeshProUGUI progressText;
    public int Highscore;
    
    public int pointsRemaining = 10;

    public RCPlaneControl rCPlaneControl;
    public RingSpawnScript ringSpawnScript;

    public int pointsLeft;

    public override void Begin(MicrogameSession session)
        {
            base.Begin(session);
            pointsLeft = pointsRemaining;
            rCPlaneControl.GameOn = true;
            UpdateProgress();
            
        }

    public void RingsCollected()
        {
            if (!isRunning) return;

            pointsLeft--;
            UpdateProgress();

            if (pointsLeft <= 0)
            {
                Win();
            }
        }
        
    public void UpdateProgress()
        { 
            progressText.text = $"Points Left: {pointsLeft}";
        }

        public void Update()
        {
            pointsLeft = pointsRemaining;
            progressText.text = $"Points Remaining: {pointsLeft}"; 
        }


    }

    
}
