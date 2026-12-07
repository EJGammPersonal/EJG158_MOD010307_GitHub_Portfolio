using UnityEngine;

public class CoinControl : MonoBehaviour
{
    public GameObject Coin;
    public int CoinResult;
    public bool coinFlipped = false;
    public RussianRouletteControl russianRouletteControl;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void FlipCoin()
    {
        CoinResult = Random.Range(0, 2);  
        if (CoinResult == 0 && coinFlipped == false)
        {
            Coin.GetComponent<Renderer>().material.color = new Color(255, 0, 0);
            russianRouletteControl.turnOrder = 1;
            coinFlipped = true;
            //russianRouletteControl.state = RevolverState.JFirst;
            Debug.Log("Jimothy Starts");
        }
        else if (CoinResult == 1 && coinFlipped == false)
        {
            Coin.GetComponent<Renderer>().material.color = new Color(0, 0, 255);
            russianRouletteControl.turnOrder = 2;
            coinFlipped = true;
           // russianRouletteControl.state = RevolverState.PFirst;
            Debug.Log("Player Starts");
        }


    }

    public void RedCoin()
    {
        Coin.GetComponent<Renderer>().material.color = new Color(255, 0, 0);
    }

    public void BlueCoin()
    {
        Coin.GetComponent<Renderer>().material.color = new Color(0, 0, 255);
    }
}
