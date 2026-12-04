using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Pickup Settings")]
    [SerializeField] Transform anchor;
    private GameObject heldObj;

    [Header("Physics Settings")]
    [SerializeField] private float pickupDistance;

    public void Interact1(InputAction.CallbackContext context)
    {

    }

    private void Update()
    {
        
    }
}
