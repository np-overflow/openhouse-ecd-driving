using UnityEngine;

public class PhotoTrigger : MonoBehaviour
{
    public GameObject PhotoTrig;
    public WebSocketInput WebSocketInput;

    void OnTriggerEnter()
    {
        PhotoTrig.SetActive(false);
        WebSocketInput.CapturePhoto();
    }
}
