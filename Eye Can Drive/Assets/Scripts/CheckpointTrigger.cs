using UnityEngine;

public class CheckpointTrigger : MonoBehaviour
{
    public GameObject LapTrig;
    public GameObject CheckpointTrig;
    public GameObject PhotoTrig;
    public GameObject PhotoTrig2;
    public WebSocketInput WebSocketInput;

    void OnTriggerEnter()
    {
        PhotoTrig.SetActive(true);
        PhotoTrig2.SetActive(true);
        LapTrig.SetActive(true);
        CheckpointTrig.SetActive(false);
        WebSocketInput.CapturePhoto();
    }
}
