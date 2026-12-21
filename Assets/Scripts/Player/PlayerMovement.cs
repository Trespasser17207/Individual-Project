using Unity.VisualScripting;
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
        if (context.started) // player has started input
        {
            if (Physics.Raycast(gameObject.transform.position, -gameObject.transform.up, out hit, 1.2f)) // send trace directly down
            {
                if (hit.collider != null) // if trace hit something
                {
                    rb.AddForce(gameObject.transform.up * 1250); // add upwards force
                    AudioManager.instance.Play(AudioManager.SoundType.Jump); // play jumping sound
                }
            }
        }
    }

    private void Update()
    {
        playerForward = camera.transform.forward * inputDirection.y; // forward direction of player
        playerRight = camera.transform.right * inputDirection.x; // right direction of player

        playerInput = playerForward + playerRight;

        playerInput.y = 0;
        playerInput.Normalize();
        rb.linearVelocity = new Vector3( playerInput.x * speedMultiplier, rb.linearVelocity.y ,playerInput.z * speedMultiplier);
    }
}
