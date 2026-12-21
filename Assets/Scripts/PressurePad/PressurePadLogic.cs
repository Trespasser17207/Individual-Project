using Unity.Hierarchy;
using UnityEngine;

public class PressurePadLogic : MonoBehaviour
{
    public GameObject pressurePadButton;

    public Material nonActivatedMaterial;
    public Material ActivatedMaterial;
    public GameObject door; // connected door

    // Update is called once per frame
    void Update()
    {
        if (pressurePadButton.transform.localPosition.y < 0.2f) // button is down
        {
            pressurePadButton.GetComponent<MeshRenderer>().material = ActivatedMaterial; // set material to green
            door.SetActive(false); // deactivate door
        }
        else // button not down
        {
            pressurePadButton.GetComponent<MeshRenderer>().material = nonActivatedMaterial; // set material to red
            door.SetActive(true); // activate door

            // this is very unoptimal but will do for now
        }
    }
}
