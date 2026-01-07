using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    public GameObject LapTrig;
    public GameObject CheckpointTrig;

    void OnTriggerEnter()
    {   
        LapTrig.SetActive(true);
        CheckpointTrig.SetActive(false);
    }
}
