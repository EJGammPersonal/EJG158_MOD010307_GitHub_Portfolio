using UnityEngine;

public class JimothyHandRight : MonoBehaviour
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
        
    }

    public void spin()
    {
        
    }

    public void Reset()
    {
        
    }

    void Update()
    {
        
    }
}
