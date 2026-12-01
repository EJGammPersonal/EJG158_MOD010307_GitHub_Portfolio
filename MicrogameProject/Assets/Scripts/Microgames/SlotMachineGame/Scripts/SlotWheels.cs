using UnityEngine;

public class SlotWheels : MonoBehaviour


{
   public GameObject CylinderOne;
    public GameObject CylinderTwo;
    public GameObject CylinderThree;
    
    void Update()
    {
    CylinderOne.transform.Rotate (0,0,180*Time.deltaTime);
    CylinderTwo.transform.Rotate (0,0,360*Time.deltaTime); 
    CylinderThree.transform.Rotate (0,0,480*Time.deltaTime); 
    }
}
