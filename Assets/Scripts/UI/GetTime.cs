using TMPro;
using UnityEngine;
using UnityEngine.ProBuilder;

public class GetTime : MonoBehaviour
{
    public static GetTime instance;
    public TextMeshProUGUI text;

    private void Awake()
    {
        instance = this;
    }
    public void GetFinalTime()
    {
        float time = Mathf.Round(Timer.Instance.timer);
        text.text = "Time in seconds:" + time.ToString();
    }
}
