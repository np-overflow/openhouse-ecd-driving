using UnityEngine;
using UnityEngine.UI;

public class LapTimeManager : MonoBehaviour
{
    public static int minuteCount;
    public static int secondCount;
    public static float msCount;
    public static string msDisplay;

    public static bool paused;

    public GameObject minuteBox;
    public GameObject secondBox;
    public GameObject msBox;

    private void Start()
    {
        minuteCount = 0;
        secondCount = 0;
        msCount = 0;
    }

    void Update()
    {
        if (paused) { return; }

        msCount += Time.deltaTime * 1000;
        msDisplay = msCount.ToString("F0");

        if (msCount >= 1000)
        {
            msCount = 0;
            secondCount += 1;
        }
        
        if (secondCount >= 60)
        {
            secondCount = 0;
            minuteCount += 1;
        }

        if (msCount < 10)
        {
            msBox.GetComponent<Text>().text = "00" + msDisplay;
        }
        else if (msCount < 100)
        {
            msBox.GetComponent<Text>().text = "0" + msDisplay;
        }
        else
        {
            msBox.GetComponent<Text>().text = msDisplay;
        }

        if (secondCount < 10)
        {
            secondBox.GetComponent<Text>().text = "0" + secondCount + ".";
        }
        else
        {
            secondBox.GetComponent<Text>().text = secondCount + ".";
        }

        if (minuteCount <= 9)
        {
            minuteBox.GetComponent<Text>().text = "0" + minuteCount + ":";
        }
        else
        {
            minuteBox.GetComponent<Text>().text = minuteCount + ":";
        }
    }
}
