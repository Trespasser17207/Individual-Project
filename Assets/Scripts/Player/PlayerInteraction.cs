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

    public GameObject pickedUpObject;
    private Rigidbody anchorRb;
    private ConfigurableJoint joint;


    [Header("Physics Settings")]
    [SerializeField] private float pickupDistance;

    private void Start()
    {
        joint = pickedUpObject.GetComponent<ConfigurableJoint>();
        anchorRb = anchor.GetComponent<Rigidbody>();
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            joint.connectedBody = anchorRb;
            JointDrive drive = new JointDrive
            {
                positionSpring = 30,
                positionDamper = 1,
                maximumForce = Mathf.Infinity
            };

            joint.xDrive = drive;
            joint.yDrive = drive;
            joint.zDrive = drive;

        }

        else if (context.canceled)
        {
            JointDrive drive = new JointDrive
            {
                positionSpring = 30,
                positionDamper = 1,
                maximumForce = 0
            };

            joint.xDrive = drive;
            joint.yDrive = drive;
            joint.zDrive = drive;

            joint.connectedBody = null;
        }
    }

}


/*
 * 
 * 
 * Debug.DrawRay(cam.transform.position, cam.transform.forward, Color.red, 2);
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
*/
