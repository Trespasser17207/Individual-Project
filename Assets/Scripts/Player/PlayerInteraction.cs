using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    public Camera cam;

    [Header("Pickup Settings")]
    [SerializeField] Transform anchor; // anchor is a small sphere placed infront of the players camera, it shares the cameras roation pivot so it is always infront of the camera
    [SerializeField] LayerMask objectLayer;
    private Rigidbody anchorRb;
    private GameObject pickedUpObject;
    private ConfigurableJoint joint;


    [Header("Physics Settings")]
    [SerializeField] private float pickupDistance;

    private void Start()
    {
        anchorRb = anchor.GetComponent<Rigidbody>();
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            {
                RaycastHit hit;
                Debug.DrawRay(cam.transform.position, cam.transform.forward, Color.red, 5);
                if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, pickupDistance, objectLayer)) // check to see if the player has requested to pick up an object
                {
                    
                    if (hit.transform.gameObject.layer != objectLayer && hit.transform.gameObject.GetComponent<ConfigurableJoint>() != null) // if the object is marked as interactable and it has a configurable joint
                    {
                        pickedUpObject = hit.transform.gameObject; // set our reference to be this newly picked up object
                        joint = pickedUpObject.GetComponent<ConfigurableJoint>(); // get the joint component
                        joint.connectedBody = anchorRb; // set the anchor of our picked up object to be the sphere infront of the camera
                        JointDrive drive = new JointDrive // class for setting the objects drive values
                        {
                            positionSpring = 200, // strength of springyness
                            positionDamper = 5,
                            maximumForce = Mathf.Infinity // how much influence the anchor has over the objects location
                        };

                        // setting all drives to be the above drive
                        joint.xDrive = drive;
                        joint.yDrive = drive;
                        joint.zDrive = drive;
                    }
                }
            }
        }

        else if (context.canceled && joint != null) // player drops object
        {
            joint = pickedUpObject.GetComponent<ConfigurableJoint>();

            if (pickedUpObject.tag != "StopperCube") // if the object is not a platform
            {
                JointDrive drive = new JointDrive 
                {
                    positionSpring = 30,
                    positionDamper = 1,
                    maximumForce = 0 // sets anchor influence to nothing
                };

                // setting all drives to zero
                joint.xDrive = drive;
                joint.yDrive = drive;
                joint.zDrive = drive;
            }

            else // object is a platform 
            {
                JointDrive drive = new JointDrive
                {
                    positionSpring = 1500, // platforms are stiffly suspended in the world
                    positionDamper = 12,
                    maximumForce = Mathf.Infinity // maximum influence
                };

                // setting drives to maximum
                joint.xDrive = drive;
                joint.yDrive = drive;
                joint.zDrive = drive;
            }
            joint.connectedBody = null; // remove the players sphere anchor from the objects main anchor point, object now has no anchor
        }
    }

}