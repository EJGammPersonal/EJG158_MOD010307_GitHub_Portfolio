using UnityEngine;

public class PlayerHandScripts : MonoBehaviour
{
public GameObject LeftHand;
public GameObject RightHand;

public void PPickup()
    {
        LeftHand.transform.position = new Vector3(-1, 1, -2);
    }

public void PSelf()
    {
        LeftHand.transform.position = new Vector3(0, 2, -2);
    }

public void PSpin()
    {
        LeftHand.transform.position = new Vector3(-1, 2, -2);
        RightHand.transform.position = new Vector3(0, 3 -2);
    }
public void PSpin2()
    {
        RightHand.transform.position = new Vector3(0, 1, -2);
    }

public void PShootJimothy()
    {
        LeftHand.transform.position = new Vector3(0, 2, 0);
    }
public void Reset()
    {
        LeftHand.transform.position = new Vector3(-4, 2, -4);
        RightHand.transform.position = new Vector3(4, 2, -4);
    }

}
