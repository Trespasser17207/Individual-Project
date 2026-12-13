using Unity.VisualScripting;
using UnityEditor.ShaderGraph.Internal;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Unity.Mathematics;

public class PlayerMovement : MonoBehaviour
{
    private Vector2 inputDirection; 
    private Rigidbody rb;
    private Vector3 playerForward; 
    private Vector3 playerRight;
    private Vector3 playerInput;


    public Camera camera; 
    public float speedMultiplier; 
    public LayerMask floorLayer;


    private void Start()
    {
        rb = GetComponent<Rigidbody>(); // get and set the players rigid body
    }

    
    public void Move(InputAction.CallbackContext context)
    {
        inputDirection = context.ReadValue<Vector2>(); // read value from Input Action
    }

    public void Jump(InputAction.CallbackContext context)
    {
        RaycastHit hit;
        Debug.DrawLine(gameObject.transform.position, gameObject.transform.position - new Vector3 (0,1.2f,0), Color.red, 2f);
        if (context.started)
        {
            if (Physics.Raycast(gameObject.transform.position, -gameObject.transform.up, out hit, 1.2f))
            {
                Debug.Log(hit.transform.gameObject);
                if (hit.collider != null)
                {
                    rb.AddForce(gameObject.transform.up * 1250);
                }
            }
        }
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
