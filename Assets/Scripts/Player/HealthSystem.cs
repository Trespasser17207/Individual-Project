using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Bar GUI")]
    [SerializeField] RectTransform healthBar; // players healthbar GUI
    private float health, maxHealth;
    private GameObject Player;

    public GameObject cam;

    Mouse mouse;

    void Start()
    {
        maxHealth = 500f;
        health = maxHealth;
        Player = gameObject;
        mouse = Mouse.current;

        //starting the background music as soon as the player spawns
        AudioManager.instance.playBackgroundMusic(AudioManager.SoundType.backgroundMusic);
      
    }

    public void burn(int damage)
    {
        if (health > 0) // player has health
        {
            health -= damage; 
            healthBar.sizeDelta = new Vector2 (health, 50); // resize healthbar
            AudioManager.instance.Play(AudioManager.SoundType.Burn); // play burning audio
        }
        else // player has died
        {
            Vector3 cameraPos = Camera.main.transform.position; // set location for new camera
            Quaternion cameraRot = Camera.main.transform.rotation; // set rotation for new camera
            GameObject newCam = Instantiate(cam, cameraPos, cameraRot); // spawn new camera (copy of the players component)
            Destroy(Player); // destroy player
            newCam.gameObject.SetActive(true); // make sure new camera is active
            Destroy(newCam.GetComponent<CameraController>()); // destroy new cameras player input
            DeathScreen.instance.EnableDeathScreen(); // enable the death screen
            Cursor.lockState = CursorLockMode.None; // cursor can move now
            Cursor.visible = true; // cursor is visible now
        }

        Debug.Log(health);
    }
}
