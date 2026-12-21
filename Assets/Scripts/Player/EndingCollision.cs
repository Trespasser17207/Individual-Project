using UnityEngine;

public class EndingCollision : MonoBehaviour
{
    public GameObject cam;
    public GameObject player;

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject == player)
        {
            EndingScreen.instance.EnableEndingScreen();

            Vector3 cameraPos = Camera.main.transform.position;
            Quaternion cameraRot = Camera.main.transform.rotation;
            GameObject newCam = Instantiate(cam, cameraPos, cameraRot);
            Destroy(player);
            newCam.gameObject.SetActive(true);
            Destroy(newCam.GetComponent<CameraController>());
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
