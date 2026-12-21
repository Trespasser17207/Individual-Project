using UnityEngine;

public class EndingCollision : MonoBehaviour
{
    public GameObject cam;
    public GameObject player;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject == player)
        {
            EndingScreen.instance.EnableEndingScreen(); //display ending ui

            Vector3 cameraPos = Camera.main.transform.position; // position for new camera
            Quaternion cameraRot = Camera.main.transform.rotation; // rotation for new camera
            GameObject newCam = Instantiate(cam, cameraPos, cameraRot); // create new camera (copy of player camera)
            Destroy(player); // destroy player
            newCam.gameObject.SetActive(true); // make sure new camera is active
            Destroy(newCam.GetComponent<CameraController>()); // destroy the movement component for the new camera
            Cursor.lockState = CursorLockMode.None; // mouse can now move
            Cursor.visible = true; // mouse is visible
        }
    }
}
