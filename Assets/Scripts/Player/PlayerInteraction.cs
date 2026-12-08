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
                if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, pickupDistance, objectLayer))
                {
                    
                    if (hit.transform.gameObject.layer != objectLayer && hit.transform.gameObject.GetComponent<ConfigurableJoint>() != null)
                    {
                        Debug.Log(hit.transform.gameObject);
                        pickedUpObject = hit.transform.gameObject;
                        joint = pickedUpObject.GetComponent<ConfigurableJoint>();
                        joint.connectedBody = anchorRb;
                        JointDrive drive = new JointDrive
                        {
                            positionSpring = 200,
                            positionDamper = 5,
                            maximumForce = Mathf.Infinity
                        };

                        joint.xDrive = drive;
                        joint.yDrive = drive;
                        joint.zDrive = drive;
                    }
                }
            }
        }

        else if (context.canceled && joint != null)
        {
            joint = pickedUpObject.GetComponent<ConfigurableJoint>();

            if (pickedUpObject.tag != "StopperCube")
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
            }

            else
            {
                JointDrive drive = new JointDrive
                {
                    positionSpring = 1500,
                    positionDamper = 20,
                    maximumForce = Mathf.Infinity
                };

                joint.xDrive = drive;
                joint.yDrive = drive;
                joint.zDrive = drive;
            }
                joint.connectedBody = null;
        }
    }

}