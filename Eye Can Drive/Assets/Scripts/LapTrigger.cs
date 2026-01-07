using UnityEngine;
using UnityEngine.UI;

public class LapTrigger : MonoBehaviour
{
    public GameObject LapTrig;
    public GameObject CheckpointTrig;

    void Start ()
    {
        LapTimeManager.paused = true;
    }

    void OnTriggerEnter()
    {
        if (LapTimeManager.paused)
        {
            LapTimeManager.paused = false;
        }
        else
        {
            LapTimeManager.paused = true;
        }

            CheckpointTrig.SetActive(true);
        LapTrig.SetActive(false);
    }
}
