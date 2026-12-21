using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingScreen : MonoBehaviour
{
    public static EndingScreen instance;
    public GameObject container;

    private void Awake()
    {
        instance = this;
    }
    public void EnableEndingScreen()
    {
        container.SetActive(true);
        GetTime.instance.GetFinalTime();
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenuScreen");
    }
}
