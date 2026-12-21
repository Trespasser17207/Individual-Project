using Unity.Hierarchy;
using UnityEngine;

public class PressurePadLogic : MonoBehaviour
{
    public GameObject pressurePadButton;

    public Material nonActivatedMaterial;
    public Material ActivatedMaterial;
    public GameObject door;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (pressurePadButton.transform.localPosition.y < 0.2f)
        {
            pressurePadButton.GetComponent<MeshRenderer>().material = ActivatedMaterial;
            door.SetActive(false);
        }
        else
        {
            pressurePadButton.GetComponent<MeshRenderer>().material = nonActivatedMaterial;
            door.SetActive(true);
        }
    }
}
