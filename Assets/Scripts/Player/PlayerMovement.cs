using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Unity.Mathematics;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 inputDirection; // X and Y values from input system
    private Rigidbody rb; // rigidbody
    private Vector3 playerForward; // vector3 used for setting the above input direction (2 dimentional) as a 3 dimentional vector
    private Vector3 playerRight;
    private Vector3 playerInput;


    public Camera camera; // players camera
    public float speedMultiplier; // public player speed attribute


    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // get and set the players rigid body
    }

    
    public void Move(InputAction.CallbackContext context)
    {
        inputDirection = context.ReadValue<Vector2>(); // read value from Input Action
    }

    private void Update()
    {
        playerForward = camera.transform.forward * inputDirection.y;
        playerRight = camera.transform.right * inputDirection.x;

        playerInput = playerForward + playerRight;

        playerInput.y = 0;
        playerInput.Normalize();
        rb.linearVelocity = new Vector3( playerInput.x * speedMultiplier, rb.linearVelocity.y ,playerInput.z * speedMultiplier) ;
    }
}
