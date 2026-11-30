using MicrogameCourse.Microgames;
using UnityEngine;

public class PlushieScoreScript : MonoBehaviour
{
    public ClawMachineGame clawMachineGame;
    public void OnTriggerEnter(Collider plushieCollision)
    {   
        
        if (plushieCollision.gameObject.CompareTag("Single"))
        {
            Debug.Log("PlushieSingleDetected");
            clawMachineGame.pointsLeft = -5;
            Debug.Log("FoxPlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Double"))
        {
            Debug.Log("PlushieDoubleDetected");
            clawMachineGame.pointsLeft = -5;
            Debug.Log("SheepPlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Triple"))
        {
            Debug.Log("PlushieTripleDetected");
            clawMachineGame.pointsLeft = -3;
            Debug.Log("TriplePlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Jumbo"))
        {
            Debug.Log("PlushieJumboDetected");
            clawMachineGame.pointsLeft = -10;
            Debug.Log("JumboPlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Legendary"))
        {
            Debug.Log("PlushieLegendaryDetected");
            clawMachineGame.pointsLeft = -25;
            Debug.Log("LegendPlushieScored");
        }
    }
}
