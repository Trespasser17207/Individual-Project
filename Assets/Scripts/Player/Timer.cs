using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    public static Timer Instance;
    public float timer;
    public TextMeshProUGUI text;

    private void Awake()
    {
        Instance = this;
    }
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        text.text = "Timer (Seconds):" + timer.ToString();
    }
}
