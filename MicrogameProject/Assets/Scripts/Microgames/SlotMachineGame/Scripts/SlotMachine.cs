using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using MicrogameCourse.Framework;
using System;
using MicrogameCourse.Microgames;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SocialPlatforms.Impl;

public class SlotMachine : MonoBehaviour



{
    public bool GameOn;
    public ScoreWeighting scoreWeighting;
    public int SlotValue; 
    public int SlotSpinCount;
    public GameObject Cherry;
    public GameObject CylinderCherry;
    public GameObject Melon;
    public GameObject CylinderMelon;    
    public GameObject Lemon;
    public GameObject CylinderLemon;
    public GameObject Heart;
    public GameObject CylinderHeart;
    public GameObject Bar;
    public GameObject CylinderBar;
    public GameObject BarBar;
    public GameObject CylinderBarBar;
    public GameObject BarBarBar;
    public GameObject CylinderBarBarBar;
    public GameObject Cleat;
    public GameObject CylinderCleat;
    public GameObject Bell;
    public GameObject CylinderBell;
    public GameObject Clover;
    public GameObject CylinderClover;
    public GameObject Sevens;
    public GameObject CylinderSevens;
    public GameObject SlotCylinder;
    public Transform CylinderLocation;
    public bool Switch = false;
    public Transform slotLocation;
    public float slotRotation;
    private GameObject currentResult;
    public bool FairPlay = false;
    
    [SerializeField] private GameObject[] SlotSprites;
    List<GameObject> SlotResults = new List<GameObject>();
    public int[] weightedChance = {15, 15, 15, 15, 15, 10, 5, 5, 2, 2, 1};
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
     public void Start()
    {
        SlotResults.Add(Cherry);
        SlotResults.Add(Melon);
        SlotResults.Add(Lemon);
        SlotResults.Add(Heart);
        SlotResults.Add(Bar);
        SlotResults.Add(BarBar);
        SlotResults.Add(BarBarBar);
        SlotResults.Add(Cleat);
        SlotResults.Add(Bell);
        SlotResults.Add(Clover);
        SlotResults.Add(Sevens);

        GameOn = true;

        Debug.Log("SpinsAttempted");
    }

    public void FairPlayOn()
    {
        FairPlay = true;
    }

    public void SwitchUsed()
    {
        if(FairPlay == false)
        {
            ShowResults();
            SlotSpinCount--;
            Switch = true;
        }
        else if(FairPlay == true)
        {
            SpinBasedPull();
            SlotSpinCount--;
            Switch = true;
        }
        
    }
    public void Update()
    {
        slotRotation = SlotCylinder.transform.eulerAngles.z;
    }
    public void ShowResults()

    {
        SlotCylinder.SetActive(false);
        int QualityOffset = 0;
        SlotValue = UnityEngine.Random.Range(1, 100); 

       for (int i = 0; i < weightedChance.Length; i++)
       {
    
         if (SlotResults[i] == Cherry)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Cherry;
            }
        if (SlotResults[i] == Melon)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Melon;
            }
        if (SlotResults[i] == Lemon)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Lemon;
            }
        if (SlotResults[i] == Heart)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Heart;
            }
        if (SlotResults[i] == Bar)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Bar;
            }
        if (SlotResults[i] == BarBar)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.BarBar;
            }
        if (SlotResults[i] == BarBarBar)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.BarBarBar;
            }
        if (SlotResults[i] == Cleat)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Cleat;
            }
        if (SlotResults[i] == Clover)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Clover;
            }
        if (SlotResults[i] == Bell)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Bell;
            }
        if (SlotResults[i] == Sevens)
            {
                scoreWeighting.a = ScoreWeighting.ResultSprite.Sevens;
            }
        if (SlotValue <= weightedChance[i] + QualityOffset)
        {
            currentResult = Instantiate(SlotResults[i], slotLocation.position, Quaternion.identity);
            return;
        }
         QualityOffset += weightedChance[i];
         
       }

    }
    public void Reset()
    {
        Switch = false;
        SlotCylinder.SetActive(true);
        Destroy(currentResult);
        Destroy(GameObject.FindWithTag("resultCylinder"));
    }

    

    public void SpinBasedPull()
    {
        
        if(slotRotation >= 0 && slotRotation < 36)
        {
            Instantiate(CylinderBar, CylinderLocation.position, Quaternion.Euler(0, 90, 0));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Bar;
        }
        else if(slotRotation >= 36 && slotRotation < 72)
        {
            Instantiate(CylinderSevens, CylinderLocation.position, Quaternion.Euler(0, 90, 57));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Sevens;
        }
        else if(slotRotation >= 72 && slotRotation < 108)
        {
            Instantiate(CylinderLemon, CylinderLocation.position, Quaternion.Euler(0, 90, 93));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Lemon;
        }
        else if(slotRotation >= 108 && slotRotation < 144)
        {
            Instantiate(CylinderHeart, CylinderLocation.position, Quaternion.Euler(0, 90, 126));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Heart;
        }
        else if(slotRotation >= 144 && slotRotation < 180)
        {
            Instantiate(CylinderClover, CylinderLocation.position, Quaternion.Euler(0, 90, 156));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Clover;
        }
        else if(slotRotation >= 180 && slotRotation < 216)
        {
            Instantiate(CylinderCleat, CylinderLocation.position, Quaternion.Euler(0, 90, 189));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Cleat;
        }
        else if(slotRotation >= 216 && slotRotation < 252)
        {
            Instantiate(CylinderCherry, CylinderLocation.position, Quaternion.Euler(0, 90, 231));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Cherry;
        }
        else if(slotRotation >= 252 && slotRotation < 288)
        {
            Instantiate(CylinderBell, CylinderLocation.position, Quaternion.Euler(0, 90, 262));
            scoreWeighting.a = ScoreWeighting.ResultSprite.Bell;
        }
        else if(slotRotation >= 288 && slotRotation < 324)
        {
            Instantiate(CylinderBarBarBar, CylinderLocation.position, Quaternion.Euler(0, 90, 291));
            scoreWeighting.a = ScoreWeighting.ResultSprite.BarBarBar;
        }
        else if(slotRotation >= 324 && slotRotation < 360)
        {
            Instantiate(CylinderBarBar, CylinderLocation.position, Quaternion.Euler(0, 90, 321));
            scoreWeighting.a = ScoreWeighting.ResultSprite.BarBar;
        }
         SlotCylinder.SetActive(false);
    }
   
}

