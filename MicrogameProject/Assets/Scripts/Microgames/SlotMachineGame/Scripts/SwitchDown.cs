using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using MicrogameCourse.Framework;
using System;
using MicrogameCourse.Microgames;
using System.Diagnostics;
using System.Collections;
public class SwitchDown : MonoBehaviour
{
    public GameObject SlotOne;
    public GameObject SlotTwo;
    public GameObject SlotThree;
    public bool PulledSwitch = false;
    public Animator anim;

    public SlotMachine SlotMachine;
    public SlotMachine2 SlotMachine2;
    public SlotMachine3 SlotMachine3;
    public ScoreWeighting scoreWeighting;
    public enum SwitchPulls {Waiting, Transition, Pull1, Pull2, Pull3, ResetPulls}
    public SwitchPulls state;
    public SlotWheels slotWheels;
    public int pullCount = 0;

    public void Start()
    {
        anim = GetComponent<Animator>();
        
    }
    public void GameOn()
    {
        state = SwitchPulls.Waiting;
        if (Keyboard.current.spaceKey.isPressed == true)
        {
            Pull1();
        }
    }

    public void Pull1()
    {
        if(Keyboard.current.spaceKey.isPressed == true)
        {
        state = SwitchPulls.Pull1;
        pullCount += 1;
        StartCoroutine(Pull1Function());
        }
    }

    IEnumerator Pull1Function()
    {
        yield return new WaitForSeconds(0.5f);
        slotWheels.CylinderOne.transform.Rotate(0, 0, 0 * Time.deltaTime);
        yield return new WaitForSeconds(0.5f);
        SlotMachine.SwitchUsed();
        state = SwitchPulls.Transition;
        StartCoroutine(Transition());
    }

    public void Pull2()
    {
        if(Keyboard.current.spaceKey.isPressed == true)
        {
            state = SwitchPulls.Pull2;
            pullCount += 1;
            StartCoroutine(Pull2Function());
        }
    }

    IEnumerator Pull2Function()
    {
        yield return new WaitForSeconds(0.5f);
        slotWheels.CylinderTwo.transform.Rotate(0, 0, 0 * Time.deltaTime);
        yield return new WaitForSeconds(0.5f);
        SlotMachine2.SwitchUsed();      
        state = SwitchPulls.Transition;
        StartCoroutine(Transition());
    }

    public void Pull3()
    {
        if(Keyboard.current.spaceKey.isPressed == true)
        {
        state = SwitchPulls.Pull3;
        pullCount += 1;
        StartCoroutine(Pull3Function());
        }
    }

    IEnumerator Pull3Function()
    {
        yield return new WaitForSeconds(0.5f);
        slotWheels.CylinderThree.transform.Rotate(0, 0, 0 * Time.deltaTime);
        yield return new WaitForSeconds(0.5f);
        SlotMachine3.SwitchUsed();
        state = SwitchPulls.Transition;
        StartCoroutine(Transition());
    }

    IEnumerator Transition()
    {
        yield return new WaitForSeconds(0.5f);
        if (pullCount == 1)
        {
            state = SwitchPulls.Pull2;
        }
        else if (pullCount == 2)
        {
            state = SwitchPulls.Pull3;
        }
        else if (pullCount == 3)
        {
            state = SwitchPulls.ResetPulls;
            StartCoroutine(ResetPulls());
        }

    IEnumerator ResetPulls()
        {
            yield return new WaitForSeconds(0.5f);
            SlotMachine.Reset();
            SlotMachine2.Reset();
            SlotMachine3.Reset();
            pullCount = 0;
            state = SwitchPulls.Waiting;
        }
    }
    //     if (Keyboard.current.spaceKey.isPressed == true && PulledSwitch == false)
    //     {
    //         anim.SetTrigger("Pull");
    //         SlotMachine.SwitchUsed();
    //         SlotMachine2.SwitchUsed();
    //         SlotMachine3.SwitchUsed();
    //         scoreWeighting.CheckLine();
    //         scoreWeighting.ScoreUpdate();
    //         PulledSwitch = true;
            
    //     }

    //     if (Keyboard.current.rKey.isPressed == true && PulledSwitch == true)
    //     {
    //         PulledSwitch = false;
    //         SlotMachine.Reset();
    //         SlotMachine2.Reset();
    //         SlotMachine3.Reset();
    //     }
    // }
    
}
