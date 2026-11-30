using MicrogameCourse.Microgames;
using UnityEngine;

public class PlushieScoreScript : MonoBehaviour
{
    public ClawMachineGame clawMachineGame;
    public void OnCollisionEnter(Collision plushieCollision)
    {   
        
        if (plushieCollision.gameObject.CompareTag("Fox"))
        {
            Debug.Log("PlushieFoxDetected");
            clawMachineGame.pointsRemaining -= 5;
            clawMachineGame.tokensLeft();
            Debug.Log("FoxPlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Sheep"))
        {
            Debug.Log("PlushieSheepDetected");
            clawMachineGame.pointsRemaining -= 5;
            clawMachineGame.tokensLeft();
            Debug.Log("SheepPlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Triple"))
        {
            Debug.Log("PlushieTripleDetected");
            clawMachineGame.pointsRemaining -= 3;
            clawMachineGame.tokensLeft();
            Debug.Log("TriplePlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Jumbo"))
        {
            Debug.Log("PlushieJumboDetected");
            clawMachineGame.pointsRemaining -= 10;
            clawMachineGame.tokensLeft();
            Debug.Log("JumboPlushieScored");
        }
        if (plushieCollision.gameObject.CompareTag("Legendary"))
        {
            Debug.Log("PlushieLegendaryDetected");
            clawMachineGame.pointsRemaining -= 25;
            clawMachineGame.tokensLeft();
            Debug.Log("LegendPlushieScored");
            
        }
    }
}
