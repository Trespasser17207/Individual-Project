using UnityEngine;

public class PressurePadLogic : MonoBehaviour
{
    public GameObject pressurePadButton;

    public Material nonActivatedMaterial;
    public Material ActivatedMaterial;
    private Rigidbody buttonRB;

    private bool buttonActivated;
    void Start()
    {
        buttonActivated = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (pressurePadButton.transform.localPosition.y < 0.2f)
        {
            pressurePadButton.GetComponent<MeshRenderer>().material = ActivatedMaterial;
            buttonActivated = true;
        }
        else
        {
            pressurePadButton.GetComponent<MeshRenderer>().material = nonActivatedMaterial;
            buttonActivated = false;
        }
    }
}
