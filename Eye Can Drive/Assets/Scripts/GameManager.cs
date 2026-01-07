using UnityEngine;
using NativeWebSocket;
using System;
using System.Text;

public class GameManager : MonoBehaviour
{

    public CarController Car;

    public GameObject needle;
    private float startPos = 220f, endPos = -41f;
    private float desiredPos;

    public float vehicleSpeed;

    WebSocket websocket;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        websocket = new WebSocket("ws://localhost:8765");

        websocket.OnOpen += () =>
        {
            Debug.Log("Connected!");
        };

        await websocket.Connect();

        SendMessage("captcha");
    }

    void FixedUpdate()
    {
        vehicleSpeed = Car.currentSpeedKmh;
        updateNeedle();
    }

    public void updateNeedle()
    {
        desiredPos = startPos - endPos;
        float temp = vehicleSpeed / 180;
        needle.transform.eulerAngles = new Vector3(0, 0, (startPos - temp * desiredPos));
    }

    public async void SendMessage(string msg)
    {
        if (websocket.State == WebSocketState.Open)
        {
            await websocket.SendText(msg);
            Debug.Log("Sent: " + msg);
        }
    }

    void Update()
    {
        websocket?.DispatchMessageQueue(); // REQUIRED for WebGL
    }
}

