using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using MicrogameCourse.Framework;
using System;
using MicrogameCourse.Microgames;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SocialPlatforms.Impl;

public class SlotMachine3 : MonoBehaviour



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
    public bool FairPlay = false;
    public Transform slotLocation;
    private GameObject currentResult;
    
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
    public void ShowResults()

    {
        SlotCylinder.SetActive(false);
        int QualityOffset = 0;
        SlotValue = UnityEngine.Random.Range(1, 100); 

       for (int i = 0; i < weightedChance.Length; i++)
       {
         if (SlotResults[i] == Cherry)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Cherry;
            }
        if (SlotResults[i] == Melon)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Melon;
            }
        if (SlotResults[i] == Lemon)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Lemon;
            }
        if (SlotResults[i] == Heart)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Heart;
            }
        if (SlotResults[i] == Bar)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Bar;
            }
        if (SlotResults[i] == BarBar)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.BarBar;
            }
        if (SlotResults[i] == BarBarBar)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.BarBarBar;
            }
        if (SlotResults[i] == Cleat)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Cleat;
            }
        if (SlotResults[i] == Clover)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Clover;
            }
        if (SlotResults[i] == Bell)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Bell;
            }
        if (SlotResults[i] == Sevens)
            {
                scoreWeighting.c = ScoreWeighting.ResultSprite.Sevens;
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
    }

    public void SpinBasedPull()
    {
        if(SlotCylinder.transform.rotation.z >= 0 && SlotCylinder.transform.rotation.z <= 36)
        {
            Instantiate(CylinderBar, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Bar;
        }
        else if(SlotCylinder.transform.rotation.z >= 36 && SlotCylinder.transform.rotation.z <= 72)
        {
            Instantiate(CylinderSevens, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Sevens;
        }
        else if(SlotCylinder.transform.rotation.z >= 72 && SlotCylinder.transform.rotation.z <= 108)
        {
            Instantiate(CylinderLemon, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Lemon;
        }
        else if(SlotCylinder.transform.rotation.z >= 108 && SlotCylinder.transform.rotation.z <= 144)
        {
            Instantiate(CylinderHeart, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Heart;
        }
        else if(SlotCylinder.transform.rotation.z >= 144 && SlotCylinder.transform.rotation.z <= 180)
        {
            Instantiate(CylinderClover, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Clover;
        }
        else if(SlotCylinder.transform.rotation.z >= 180 && SlotCylinder.transform.rotation.z <= 216)
        {
            Instantiate(CylinderCleat, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Cleat;
        }
        else if(SlotCylinder.transform.rotation.z >= 216 && SlotCylinder.transform.rotation.z <= 252)
        {
            Instantiate(CylinderCherry, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Cherry;
        }
        else if(SlotCylinder.transform.rotation.z >= 252 && SlotCylinder.transform.rotation.z <= 288)
        {
            Instantiate(CylinderBell, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.Bell;
        }
        else if(SlotCylinder.transform.rotation.z >= 288 && SlotCylinder.transform.rotation.z <= 324)
        {
            Instantiate(CylinderBarBarBar, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.BarBarBar;
        }
        else if(SlotCylinder.transform.rotation.z >= 324 && SlotCylinder.transform.rotation.z <= 360)
        {
            Instantiate(CylinderBarBar, CylinderLocation.position, Quaternion.identity);
            scoreWeighting.c = ScoreWeighting.ResultSprite.BarBar;
        }
         
    }
   
   
}