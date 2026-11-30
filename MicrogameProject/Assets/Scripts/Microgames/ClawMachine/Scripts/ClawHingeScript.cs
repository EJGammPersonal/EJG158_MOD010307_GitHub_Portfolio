using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ClawHingeScript : MonoBehaviour
{
    public HingeJoint[] clawJoints;
    public float openVelocity = -100f;
    public float closeVelocity = 100f;
    public float motorPower = 100f;
    public MyButton button;

    public void ClawState(bool closing)
    {
        Debug.Log("Bool Started");
        float targetVelocit = closing ? closeVelocity : openVelocity;
        foreach (var joint in clawJoints)
        {
            joint.useMotor = true;
            JointMotor motor = joint.motor;
            motor.targetVelocity = targetVelocit;
            motor.force = motorPower;
            joint.motor = motor;
            Debug.Log("Motor Applied");
        }
    }

    void Update()
    {
        if(Keyboard.current.spaceKey.isPressed == true)
        {
            ClawState(true);
        }
       else if(Keyboard.current.spaceKey.isPressed == false)
        {
            ClawState(false);
        }
        else if(button.buttonPressed == true)
        {
            ClawState(true);
        }
        else if(button.buttonPressed == false)
        {
            ClawState(false);
        }
    }
}
