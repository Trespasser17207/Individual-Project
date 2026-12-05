using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Camera cam;

    [Header("Pickup Settings")]
    [SerializeField] Transform anchor;
    [SerializeField] LayerMask objectLayer;

    private GameObject pickedUpObject;
    private Rigidbody anchorRb;
    private ConfigurableJoint joint;

    

    [Header("Physics Settings")]
    [SerializeField] private float pickupDistance;

    public void Interact(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Debug.DrawRay(cam.transform.position, cam.transform.forward, Color.red, 2);
            RaycastHit hit;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, pickupDistance))
            {
                if (hit.transform.gameObject.layer == objectLayer)
                {
                    Debug.Log("hit interactable");
                    pickedUpObject = hit.transform.gameObject;
                    joint = pickedUpObject.GetComponent<ConfigurableJoint>();
                    joint.connectedBody = anchorRb;

                }
            }
        }

        else if (context.canceled)
        {
            pickedUpObject = null;
        }
    }

}
