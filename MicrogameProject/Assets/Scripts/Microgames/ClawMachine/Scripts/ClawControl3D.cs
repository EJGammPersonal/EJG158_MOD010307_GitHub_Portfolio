using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ClawControl3D : MonoBehaviour
{
    public MyButton upButton;
    public MyButton downButton;
    public MyButton leftButton;
    public MyButton rightButton;
    public MyButton grabButton;
    public MyButton descendButton;
    public MyButton ascendButton;
    public Rigidbody rb;
    public bool GameOn;
    public bool clawActive;
    public bool canAscend = true;
    public bool canDescend = true;
    public bool canForward = true;
    public bool canBack = true;
    public bool canLeft = true;
    public bool canRight = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void FixedUpdate()
    {
        var keyboard = Keyboard.current;

        if ((keyboard != null && keyboard.wKey.isPressed && canForward == true) || (upButton != null && upButton.buttonPressed && canForward == true))
        {
         MoveUp();
        }
        
        if ((keyboard != null && keyboard.sKey.isPressed && canBack == true) || (downButton != null && downButton.buttonPressed && canBack == true))
        {
         MoveDown();
        }
         if ((keyboard != null && keyboard.aKey.isPressed && canLeft == true) || (leftButton != null && leftButton.buttonPressed && canLeft == true))
        {
         MoveLeft();
        }
         if ((keyboard != null && keyboard.dKey.isPressed && canRight == true) || (rightButton != null && rightButton.buttonPressed && canRight == true))
        {
         MoveRight();
        }
         if ((keyboard != null && keyboard.qKey.isPressed && canDescend == true) || (descendButton != null && descendButton.buttonPressed && canDescend == true))
        {
         Descend();
        }
        if ((keyboard != null && keyboard.eKey.isPressed && canAscend == true) || (ascendButton != null && ascendButton.buttonPressed && canAscend == true))
        {
            Ascend();
        }
        if (keyboard != null && keyboard.pKey.isPressed)
        {
            Breaks();
        }
         else
        {
             rb.linearVelocity = Vector3.zero;
             rb.angularVelocity = Vector3.zero;
         }
    }

    public void OnTriggerEnter(Collider maxUpDown)
    {
        if (maxUpDown.gameObject.CompareTag("maxUp"))
        {  
            canAscend = false;
        }

        if (maxUpDown.gameObject.CompareTag("maxDown"))
        {
            canDescend = false;
        }

        if (maxUpDown.gameObject.CompareTag("maxForward"))
        {
            canForward = false;
        }

        if (maxUpDown.gameObject.CompareTag("maxBack"))
        {
            canBack = false;
        }

        if (maxUpDown.gameObject.CompareTag("maxLeft"))
        {
            canLeft = false;
        }

        if (maxUpDown.gameObject.CompareTag("maxRight"))
        {
            canRight = false;
        }
    }

    public void OnTriggerExit(Collider maxUpDown)
    {
        if (maxUpDown.gameObject.CompareTag("maxUp"))
        {  
            canAscend = true;
        }

        if (maxUpDown.gameObject.CompareTag("maxDown"))
        {
            canDescend = true;
        }

        if (maxUpDown.gameObject.CompareTag("maxForward"))
        {
            canForward = true;
        }

        if (maxUpDown.gameObject.CompareTag("maxBack"))
        {
            canBack = true;
        }

        if (maxUpDown.gameObject.CompareTag("maxLeft"))
        {
            canLeft = true;
        }

        if (maxUpDown.gameObject.CompareTag("maxRight"))
        {
            canRight = true;
        }
    }

   

    
    


    public void MoveUp()
    {
        rb.AddRelativeForce(0,0,80);
    }
    
    public void MoveDown()
    {
        rb.AddRelativeForce(0,0,-80);
    }

    public void MoveLeft()
    {
        rb.AddRelativeForce(-80,0,0);
    }

    public void MoveRight()
    {
        rb.AddRelativeForce(80,0,0);
    }

    public void Descend()
    {
        rb.AddRelativeForce(0,-60,0);
    }

    public void Ascend()
    {
        rb.AddRelativeForce(0,60,0);
    }

    public void Breaks()
    {
        rb.AddRelativeForce(0, 0, 0);
    }
}
