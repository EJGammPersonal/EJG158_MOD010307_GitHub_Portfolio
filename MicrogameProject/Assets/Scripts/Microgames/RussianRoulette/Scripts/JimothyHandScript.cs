using UnityEngine;

public class JimothyHandScript : MonoBehaviour
{
   public GameObject RightHand;
   public GameObject LeftHand;
    public void wave()
    {
        RightHand.transform.position = new Vector3(-7, 5, 10);
    }

    public void pickUp()
    {
        RightHand.transform.position = new Vector3(-1, 1, -1);
    }

    public void choosing()
    {
        RightHand.transform.position = new Vector3(-1, 2, 2);
    }

    public void shootPlayer()
    {
        RightHand.transform.position = new Vector3(0, 2, 0);
    }

    public void shootJimothy()
    {
        RightHand.transform.position = new Vector3(-8, 3, 8);
    }

    public void spin()
    {
        RightHand.transform.position = new Vector3(-1, 2, 2);
        LeftHand.transform.position = new Vector3(0, 3, 2);
    }

    public void spin2()
    {
        LeftHand.transform.position = new Vector3(0, 1, 2);
    }

    public void Reset()
    {
        RightHand.transform.position = new Vector3(-4, 2, 4);
        LeftHand.transform.position = new Vector3(4, 2, 4);
    }

    void Update()
    {
        
    }
}
