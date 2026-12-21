using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float sensX;
    public float sensY;

    private float xRot;
    Vector2 look;
    Mouse mouse;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mouse = Mouse.current;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    // Update is called once per frame
    void Update()
    {
        look = mouse.delta.ReadValue();

        xRot -= look.y;
        xRot = Mathf.Clamp(xRot, -120f, 120f); // clamping the players up/down look values so tey cant invert their head

        transform.localRotation = Quaternion.Euler(xRot * sensY, 0, 0); //rotate the camera up/down
        transform.parent.Rotate(0f, look.x * sensX, 0f); // rotate the player capsule on the Y axis
    }
}
