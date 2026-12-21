using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class HealthSystem : MonoBehaviour
{
    [Header("Health Bar GUI")]
    [SerializeField] RectTransform healthBar;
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
        if (health > 0)
        {
            health -= damage;
            healthBar.sizeDelta = new Vector2 (health, 50);
            AudioManager.instance.Play(AudioManager.SoundType.Burn);
        }
        else
        {
            Vector3 cameraPos = Camera.main.transform.position;
            Quaternion cameraRot = Camera.main.transform.rotation;
            GameObject newCam = Instantiate(cam, cameraPos, cameraRot);
            Destroy(Player);
            newCam.gameObject.SetActive(true);
            Destroy(newCam.GetComponent<CameraController>());
            DeathScreen.instance.EnableDeathScreen();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        Debug.Log(health);
    }
}
