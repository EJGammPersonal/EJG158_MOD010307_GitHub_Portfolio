using UnityEngine;

public class RevolverMovement : MonoBehaviour
{
    public GameObject Revolver;

    public void Reset()
    {
        Revolver.transform.position = new Vector3(0,0,0);
        Revolver.transform.rotation = Quaternion.Euler(90, 0, 0);
    }

    public void JimothyChoosing()
    {
        Revolver.transform.position = new Vector3(0,2,2);
        Revolver.transform.rotation = Quaternion.Euler(0,0,30);
    }

    public void PlayerPickup()
    {
        
    }

    public void PlayerSpin()
    {
        
    }

    public void JimothySpin()
    {
        Revolver.transform.position = new Vector3(0, 2, 2);
        Revolver.transform.rotation = Quaternion.Euler(0, 0, 30);
    }

    public void JimothyShoot()
    {
        Revolver.transform.position = new Vector3(-7, 3, 8);
        Revolver.transform.rotation = Quaternion.Euler(0, 0, 20);
    }
    public void JShootPlayer()
    {
        Revolver.transform.position = new Vector3(0, 2, -2);
        Revolver.transform.rotation = Quaternion.Euler(0, 90, 0);
    }
    public void PShootJimothy()
    {
        
    }
    void Update()
    {
        
    }
}
