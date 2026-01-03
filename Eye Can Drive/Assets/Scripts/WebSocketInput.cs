using NativeWebSocket;
using System;
using System.Text;
using UnityEngine;

[Serializable]
public class CarInputData
{
    public float move;
    public float steer;
    public bool brake;
}

public class WebSocketInput : MonoBehaviour
{
    public static WebSocketInput Instance;

    public float moveInput;
    public float steerInput;
    public bool brake;

    private WebSocket websocket;

    async void Awake()
    {
        Debug.Log("WS Awake");

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        websocket = new WebSocket("ws://127.0.0.1:8765");

        websocket.OnOpen += () =>
        {
            Debug.Log("Websocket open.");
        };

        websocket.OnMessage += (bytes) =>
        {
            var message = Encoding.UTF8.GetString(bytes);
            var data = JsonUtility.FromJson<CarInputData>(message);
            moveInput = data.move;
            steerInput = data.steer;
            brake = data.brake;
        };

        websocket.OnError += (e) =>
        {
            Debug.LogError(e);
        };

        websocket.OnClose += (e) =>
        {
            Debug.Log("WS CLOSED: " + e);
        };

        await websocket.Connect();
    }

    void Update()
    {
#if !UNITY_WEBGL || UNITY_EDITOR
        if (websocket != null)
            websocket.DispatchMessageQueue();
#endif
    }

    async void OnApplicationQuit()
    {
        if (websocket != null)
            await websocket.Close();
    }
}
