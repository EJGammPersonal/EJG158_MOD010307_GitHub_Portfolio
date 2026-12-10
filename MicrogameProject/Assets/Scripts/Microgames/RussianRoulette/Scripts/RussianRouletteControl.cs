using System.Collections;
using MicrogameCourse.Microgames;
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
    public int JimothyAction;
    public bool GameOn;
    public GameObject Water1;
    public GameObject Water2;
    public Button Self;
    public Button Fire;
    public RussianRouletteGame russianRouletteGame;
    public TextMeshProUGUI PlayersPoints;
    public TextMeshProUGUI TurnCounter;
    public JimothyHandScript jimothyHandScript;
    public PlayerHandScripts playerHandScripts;
    public RevolverMovement revolverMovement;
    public int Streak;
    public void GameStart()
    {
        GameOn = true;
        state = RevolverState.Loading;
        StartCoroutine(RouletteSetup());
    }

    IEnumerator RouletteSetup()
    {
        Water1.SetActive(false);
        Water2.SetActive(false);
        GameMaster.text = "Hey man, How are you?";
        jimothyHandScript.wave();
        yield return new WaitForSeconds(2f);
        GameMaster.text = "When you're ready, Flip this coin";
        yield return new WaitForSeconds(2f);
        GameMaster.text = "Blue for you first, Red for me.";
        jimothyHandScript.Reset();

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
        TurnCount = 0;
        yield return new WaitForSeconds(2f);
        state = RevolverState.PlayerTurn;
        StartCoroutine(PlayerTurn());
        // state = RevolverState.JimothyTurn;
        // StartCoroutine(JimothyTurn());
    }

    IEnumerator JFirst()
    {
        GameMaster.text = "Lucky me! I go first!";
        yield return new WaitForSeconds(2f);
        GameMaster.text = "The Barrel Spins, The Game Begins";
        BulletChamber = Random.Range(1, 6);
        TurnCount = 0;
        yield return new WaitForSeconds(2f);
        state = RevolverState.JimothyTurn;
        StartCoroutine(JimothyTurn());
        // state = RevolverState.PlayerTurn;
        // StartCoroutine(PlayerTurn());

    }

    IEnumerator PlayerTurn()
    {
        jimothyHandScript.Reset();
        revolverMovement.Reset();
        TurnCount += 1;
        state = RevolverState.PlayerTurn;
        GameMaster.text = "It's your turn";
        coinControl.BlueCoin();
        yield return new WaitForSeconds(2f);
        // state = RevolverState.JimothyTurn;
        // StartCoroutine(JimothyTurn());
    }

    IEnumerator JimothyTurn()
    {
        playerHandScripts.Reset();
        revolverMovement.Reset();
        JimothyAction = Random.Range(0, 5);
        jimothyHandScript.choosing();
        TurnCount += 1;
        state = RevolverState.JimothyTurn;
        GameMaster.text = "It's Jimothy's turn";
        coinControl.RedCoin();
        yield return new WaitForSeconds(2f);
        if (JimothyAction <= 2)
        {
            jimothyHandScript.shootJimothy();
            revolverMovement.JimothyShoot();
            GameMaster.text = "Jimothy Takes his turn";
            yield return new WaitForSeconds(2f);
            PullJimothy();
        }
        if (JimothyAction == 3)
        {   
            jimothyHandScript.shootPlayer();
            revolverMovement.JShootPlayer();
            GameMaster.text = "Jimothy Aims for you!";
            yield return new WaitForSeconds(2f);
            ShootPlayer();
        }
        if (JimothyAction == 4)
        {   
            jimothyHandScript.spin();
            revolverMovement.JimothySpin();
            GameMaster.text = "Jimothy Spins the barrel";
            yield return new WaitForSeconds(2f);
            jimothyHandScript.spin2();
            yield return new WaitForSeconds(2f);
            JSpinning();
        }
        // state = RevolverState.PlayerTurn;
        // StartCoroutine(PlayerTurn());
    }
    IEnumerator PlayerDeath()
    {
        GameMaster.text = "Looks like I win again. Better luck Next time";
        yield return new WaitForSeconds(2f);
        russianRouletteGame.LoseGame();
    }

    IEnumerator JimothyDeath()
    {   
        Water1.SetActive(true);
        Water2.SetActive(true);
        GameMaster.text = "Darn, You win this round.";
        yield return new WaitForSeconds(2f);
        russianRouletteGame.WinGame();
    }

    public void PullSelf()
    {
        if (state != RevolverState.PlayerTurn)
        {
            GameMaster.text = "It's not your turn, Patience...";
        }
        else if (state == RevolverState.PlayerTurn)
        {
           StartCoroutine(PullSelfEnum());
        }
    }

    IEnumerator PullSelfEnum()
    {
        if(TurnCount == BulletChamber)
            {
                playerHandScripts.PSelf();
                revolverMovement.PSelf();
                yield return new WaitForSeconds(2f);
                StartCoroutine(PlayerDeath());
                state = RevolverState.Dead;
            }
            else if(TurnCount != BulletChamber)
            {
                playerHandScripts.PSelf();
                revolverMovement.PSelf();
                yield return new WaitForSeconds(2f);
                GameMaster.text = "CLICK! You're safe";
                PPoints += 1;
                state = RevolverState.JimothyTurn;
                StartCoroutine(JimothyTurn());
            }
    }

    IEnumerator PSpinningEnum()
    {
            BulletChamber = Random.Range(1, 6);
            playerHandScripts.PSpin();
            revolverMovement.PlayerSpin();
            yield return new WaitForSeconds (2f);
            playerHandScripts.PSpin2();
            PPoints -= 1;
            TurnCount = 0;
            GameMaster.text = "You spin the barrel, the bullet is now somewhere else";
            yield return new WaitForSeconds (2f);
            state = RevolverState.JimothyTurn;
            StartCoroutine(JimothyTurn());
    }

    public void PSpinning()
    {
        if(state == RevolverState.PlayerTurn && PPoints >= 1)
        {
           StartCoroutine(PSpinningEnum());
        }
        if (state != RevolverState.PlayerTurn || PPoints <= 1)
        {
            return;
        }
    }
    
    IEnumerator ShootJimEnum()
    {
        if (TurnCount == BulletChamber)
            {   
                playerHandScripts.PShootJimothy();
                revolverMovement.PShootJimothy();
                yield return new WaitForSeconds(2f);
                StartCoroutine(JimothyDeath());
            }
            else
            {
                playerHandScripts.PShootJimothy();
                revolverMovement.PShootJimothy();
                yield return new WaitForSeconds(2f);
                GameMaster.text = "Nothing happens when you pull";
                PPoints -= 1;
                state = RevolverState.JimothyTurn;
                StartCoroutine(JimothyTurn());
            }
    }
    public void ShootJimothy()
    {
        if (state == RevolverState.PlayerTurn && BulletChamber == TurnCount)
        {
            StartCoroutine(ShootJimEnum());
        }
        if (state == RevolverState.PlayerTurn && BulletChamber != TurnCount)
        {
            StartCoroutine(ShootJimEnum());
        }
        
    }

    public void PullJimothy()
    {
        if (state == RevolverState.JimothyTurn)
        {
            if(TurnCount == BulletChamber)
            {
                jimothyHandScript.shootJimothy();
                revolverMovement.JimothyShoot();
                StartCoroutine(JimothyDeath());
                state = RevolverState.Victory;
            }
            else if(TurnCount != BulletChamber)
            {
                jimothyHandScript.shootJimothy();
                revolverMovement.JimothyShoot();
                GameMaster.text = "CLICK! Your turn...";
                StartCoroutine(PlayerTurn());
                state = RevolverState.PlayerTurn;
            }
        }
    }

    public void JSpinning()
    {
        if (state != RevolverState.JimothyTurn)
        {
            return;
        }
        else if(state == RevolverState.JimothyTurn)
        {
            jimothyHandScript.spin();
            revolverMovement.JimothySpin();
            BulletChamber = Random.Range(1, 6);
            TurnCount = 0;
            jimothyHandScript.spin2();
            GameMaster.text = "Jimothy spins the barrel, the bullet is now somewhere else";
            state = RevolverState.PlayerTurn;
            StartCoroutine(PlayerTurn());
        }
    }

    public void ShootPlayer()
    {
        if (state == RevolverState.JimothyTurn && BulletChamber == TurnCount)
        {
                    StartCoroutine(PlayerDeath());
        }   
        else
         {
                    GameMaster.text = "Jimothy tries to shoot you, But the Gun Clicks!";
                    state = RevolverState.PlayerTurn;
                    StartCoroutine(PlayerTurn());
        }
    }

    public void Update()
    {
        TurnCounter.text = $"Turn: {TurnCount}";
        PlayersPoints.text = $"Points: {PPoints}";

    }
}




