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
    public Button Up;
    public Button Down;
    public Rigidbody rb;
    public bool GameOn;
    public bool clawActive;
    public bool canAscend;
    public bool canDescend = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        var keyboard = Keyboard.current;

        if ((keyboard != null && keyboard.wKey.isPressed) || (upButton != null && upButton.buttonPressed))
        {
         MoveUp();
        }
        
        if ((keyboard != null && keyboard.sKey.isPressed) || (downButton != null && downButton.buttonPressed))
        {
         MoveDown();
        }
         if ((keyboard != null && keyboard.aKey.isPressed) || (leftButton != null && leftButton.buttonPressed))
        {
         MoveLeft();
        }
         if ((keyboard != null && keyboard.dKey.isPressed) || (rightButton != null && rightButton.buttonPressed))
        {
         MoveRight();
        }
         if ((keyboard != null && keyboard.mKey.isPressed && canDescend == true) || (descendButton != null && descendButton.buttonPressed && canDescend == true))
        {
         Descend();
        }

         else
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        if ((keyboard != null && keyboard.uKey.isPressed && canAscend == true) || (grabButton != null && grabButton.buttonPressed && canAscend == true))
        {
            Ascend();
        }
    }


    public void MoveUp()
    {
        rb.AddRelativeForce(0,0,20);
    }
    
    public void MoveDown()
    {
        rb.AddRelativeForce(0,0,-2);
    }

    public void MoveLeft()
    {
        rb.AddRelativeForce(-20,0,0);
    }

    public void MoveRight()
    {
        rb.AddRelativeForce(20,0,0);
    }

    public void Descend()
    {
        rb.AddRelativeForce(0,-20,0);
        canAscend = true;
        canDescend = false;
    }

    public void Ascend()
    {
        rb.AddRelativeForce(0,20,0);
        canAscend = false;
        canDescend = true;
    }
}
