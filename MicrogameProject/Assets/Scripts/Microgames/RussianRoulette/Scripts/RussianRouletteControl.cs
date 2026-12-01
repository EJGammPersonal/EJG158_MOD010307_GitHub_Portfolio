using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

using UnityEngine.UI;



public class RussianRouletteControl : MonoBehaviour
{
    public GameObject revolver;
    public GameObject Jimothy;
    public GameObject bullet;
    public enum RevolverState {Loading, Waiting, PFirst, JFirst, PlayerTurn, JimothyTurn, PlayerShooting, JimothyShooting, Victory, Dead}
    public RevolverState state;
    public bool CoinFlipped = false;
    public int BulletChamber;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshProUGUI GameMaster;
    public CoinControl coinControl;
    public int turnOrder;
    public int JimAI;
    public bool PSpun;
    public bool JSpun;
    public bool PShotJim;
    public bool JShotPlayer;
    public int TurnCount;
    public int PPoints;
    public int JPoints;
    public bool GameOn;
    public Button Self;
    public Button Fire;
    public void GameStart()
    {
        GameOn = true;
        state = RevolverState.Loading;
        StartCoroutine(RouletteSetup());
    }

    IEnumerator RouletteSetup()
    {
        GameMaster.text = "Welcome to my game...";
        yield return new WaitForSeconds(2f);
        GameMaster.text = "When you're ready, Flip this coin";
        yield return new WaitForSeconds(2f);
        GameMaster.text = "Blue for you first, Red for me.";

        state = RevolverState.Waiting;
        yield return StartCoroutine(Waiting());

        IEnumerator Waiting()
    {
    
        yield return new WaitUntil(() => turnOrder == 1 || turnOrder == 2);

        if (turnOrder == 1)
        {
            state = RevolverState.JimothyTurn;
            Debug.Log("JimothyTurnBegins");
            StartCoroutine(JFirst());
            
        }
        
        else if (turnOrder == 2)
        {
            state = RevolverState.PlayerTurn;
            Debug.Log("PlayerTurnBegins");
            StartCoroutine(PFirst());   
        }
        
    }

    
        
    }

    IEnumerator PFirst()
    {
        GameMaster.text = "Lucky you... It chose Blue...";
        yield return new WaitForSeconds(2f);
        GameMaster.text = "The Barrel Spins, The Game Begins";
        BulletChamber = Random.Range(1, 6);
        TurnCount += 1;
        yield return new WaitForSeconds(2f);
        state = RevolverState.JimothyTurn;
        StartCoroutine(JimothyTurn());
    }

    IEnumerator JFirst()
    {
        GameMaster.text = "Your luck's dead! Coin chose red!";
        GameMaster.text = "The Barrel Spins, The Game Begins";
        BulletChamber = Random.Range(1, 6);
        TurnCount += 1;
        yield return new WaitForSeconds(2f);
        state = RevolverState.PlayerTurn;
        StartCoroutine(PlayerTurn());

    }

    IEnumerator PlayerTurn()
    {
        TurnCount += 1;
        yield return new WaitForSeconds(2f);
        state = RevolverState.JimothyTurn;
        StartCoroutine(JimothyTurn());
    }

    IEnumerator JimothyTurn()
    {
        TurnCount += 1;
        yield return new WaitForSeconds(2f);
        state = RevolverState.PlayerTurn;
        StartCoroutine(PlayerTurn());
    }

    IEnumerator PlayerDeath()
    {
        yield return new WaitForSeconds(2f);
    }

    IEnumerator JimothyDeath()
    {
        yield return new WaitForSeconds(2f);
    }

    public void PullSelf()
    {
        if (state != RevolverState.PlayerTurn)
        {
            GameMaster.text = "It's not your turn, Patience...";
        }
        else if (state == RevolverState.PlayerTurn)
        {
            if(TurnCount == BulletChamber)
            {
                StartCoroutine(PlayerDeath());
                state = RevolverState.Dead;
            }
            else if(TurnCount != BulletChamber)
            {
                GameMaster.text = "CLICK! You're safe";
                StartCoroutine(JimothyTurn());
                state = RevolverState.JimothyTurn;
            }
        }
    }
    
    public void ShootJimothy()
    {
        if (state == RevolverState.PlayerTurn)
        {
            if (PPoints >=1)
            {
                StartCoroutine(JimothyDeath());
            }
            else return;
        }
        
    }

    public void PullJimothy()
    {
        if (state == RevolverState.JimothyTurn)
        {
            if(TurnCount == BulletChamber)
            {
                StartCoroutine(JimothyDeath());
                state = RevolverState.Victory;
            }
            else if(TurnCount != BulletChamber)
            {
                GameMaster.text = "CLICK! Your turn...";
                StartCoroutine(PlayerTurn());
                state = RevolverState.PlayerTurn;
            }
        }
    }

}

