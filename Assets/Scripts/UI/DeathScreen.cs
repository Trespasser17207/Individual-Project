using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScreen : MonoBehaviour
{
    public static DeathScreen instance;
    public GameObject container;

    private void Awake()
    {
        instance = this;
    }
    public void EnableDeathScreen()
    {
        container.SetActive(true);
    }
    public void Respawn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenuScreen");
    }
}
