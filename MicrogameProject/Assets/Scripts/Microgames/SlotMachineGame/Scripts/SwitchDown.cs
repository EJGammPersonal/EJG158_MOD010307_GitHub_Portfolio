using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using MicrogameCourse.Framework;
using System;
using MicrogameCourse.Microgames;
using System.Collections;
using UnityEngine.UIElements;
using Unity.VisualScripting;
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
        Debug.Log("SwitchDownGameOnCalled");
        state = SwitchPulls.Waiting;
        StartCoroutine(Transition());
        
    }

    public void PullSwitch()
    {
        if(pullCount == 0)
        {
            pullCount += 1;
            anim.SetTrigger("Pull");
            state = SwitchPulls.Pull1;
            StartCoroutine(Pull1Function());
        }
        else if (pullCount == 1)
        {
            pullCount += 1;
            anim.SetTrigger("Pull");
            state = SwitchPulls.Pull2;
            StartCoroutine(Pull2Function());
        }
        else if (pullCount == 2)
        {
            pullCount += 1;
            anim.SetTrigger("Pull");
            state = SwitchPulls.Pull3;
            StartCoroutine(Pull3Function());
        }
    }
    // public void Pull1()
    // {
    //     Debug.Log("Pull1Called");
    //     if(Keyboard.current.spaceKey.isPressed == true && state == SwitchPulls.Waiting)
    //     {
    //     state = SwitchPulls.Pull1;
    //     pullCount += 1;
    //     anim.SetTrigger("Pull");
    //     StartCoroutine(Pull1Function());
    //     Debug.Log("Pull1Completed ");
    //     }
    // }

    IEnumerator Pull1Function()
    {
        Debug.Log("Pull1FunctionCalled");
        yield return new WaitForSeconds(0.5f);
        slotWheels.CylinderOne.transform.Rotate(0, 0, 0 * Time.deltaTime);
        SlotMachine.SwitchUsed();
        state = SwitchPulls.Transition;
        StartCoroutine(Transition());
        Debug.Log("Pull1FunctionCompleted");
    }

    // public void Pull2()
    // {
    //     if(Keyboard.current.spaceKey.isPressed == true)
    //     {
    //         state = SwitchPulls.Pull2;
    //         pullCount += 1;
    //         anim.SetTrigger("Pull");
    //         StartCoroutine(Pull2Function());
    //     }
    // }

    IEnumerator Pull2Function()
    {
        yield return new WaitForSeconds(0.5f);
        slotWheels.CylinderTwo.transform.Rotate(0, 0, 0 * Time.deltaTime);
        SlotMachine2.SwitchUsed();      
        state = SwitchPulls.Transition;
        StartCoroutine(Transition());
    }

    // public void Pull3()
    // {
    //     if(Keyboard.current.spaceKey.isPressed == true && state == SwitchPulls.Transition)
    //     {
    //     state = SwitchPulls.Pull3;
    //     pullCount += 1;
    //     anim.SetTrigger("Pull");
    //     StartCoroutine(Pull3Function());
    //     }
    // }

    IEnumerator Pull3Function()
    {
        yield return new WaitForSeconds(0.5f);
        slotWheels.CylinderThree.transform.Rotate(0, 0, 0 * Time.deltaTime);
        SlotMachine3.SwitchUsed();
        scoreWeighting.CheckLine();
        scoreWeighting.ScoreUpdate();
        state = SwitchPulls.Transition;
        StartCoroutine(Transition());
    }

    IEnumerator Transition()
    {
        yield return new WaitForSeconds(0.5f);
        if (pullCount == 0)
        {
            yield return new WaitUntil(() => (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) || Keyboard.current != null && Mouse.current.leftButton.isPressed);
            state = SwitchPulls.Pull1;
            PullSwitch();
        }
        else if (pullCount == 1)
        {
            yield return new WaitUntil(() => (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) || Keyboard.current != null && Mouse.current.leftButton.isPressed);
            state = SwitchPulls.Pull2;
            PullSwitch();
        }
        else if (pullCount == 2)
        {
            yield return new WaitUntil(() => (Keyboard.current != null && Keyboard.current.spaceKey.isPressed) || (Mouse.current != null && Mouse.current.leftButton.isPressed));
            state = SwitchPulls.Pull3;
            PullSwitch();
        }
        else if (pullCount == 3)
        {
            state = SwitchPulls.ResetPulls;
            StartCoroutine(ResetPulls());
        }
    }

    IEnumerator ResetPulls()
    {
        yield return new WaitForSeconds(0.5f);
        SlotMachine.Reset();
        SlotMachine2.Reset();
        SlotMachine3.Reset();
        pullCount = 0;
        state = SwitchPulls.Waiting;
        StartCoroutine(Transition());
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
