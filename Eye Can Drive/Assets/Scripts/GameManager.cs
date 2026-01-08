using UnityEngine;
using NativeWebSocket;
using System;
using System.Text;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public CarController Car;

    public GameObject needle;
    private float startPos = 220f, endPos = -41f;
    private float desiredPos;

    public float vehicleSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Reset();
        }
    }

    public void Reset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        //Car.GameResetTele();
    }
}

