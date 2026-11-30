using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using MicrogameCourse.Framework;
using System;
using MicrogameCourse.Microgames;

public class CameraScript : MonoBehaviour
{   
    public Rigidbody rb;
    public void Right()
    {
            rb.AddRelativeForce(40,0,0);
    }
    
    public void Left()
    {
            rb.AddRelativeForce(-40,0,0);  
    }
    
    public void Stop()
    {
            rb.AddRelativeForce(20,0,0);
    }

    public void Rail()
    {
        rb.AddRelativeForce(-20,0,0);
    }
}


        

        

