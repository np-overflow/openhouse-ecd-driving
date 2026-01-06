using UnityEngine;
using System;
using System.Collections.Generic;

public class CarController : MonoBehaviour
{
    public enum Axel
    {
        Front,
        Rear
    }

    [Serializable]
    public struct Wheel
    {
        public GameObject wheelModel;
        public WheelCollider wheelCollider;
        public Axel axel;
    }

    public bool webSocket = false;

    public float maxAcceleration = 30.0f;
    public float brakeAcceleration = 50.0f;
    public float maxSpeedKmh = 60f;
    public float currentSpeedKmh = 0f;

    public float radius = 6.0f;
    public float turnSensitivity = 1.0f;
    //public float maxSteerAngle = 30.0f;

    public float downForce;

    public Vector3 _centerOfMass;

    public List<Wheel> wheels;

    float moveInput;
    float steerInput;

    private Rigidbody carRb;

    void Start()
    {
        carRb = GetComponent<Rigidbody>();
        carRb.centerOfMass = _centerOfMass;
    }

    void Update()
    {
        GetInputs();
        AnimatedWheels();
    }

    void FixedUpdate()
    {
        Move();
        Steer();
        Brake();
        addDownForce();
    }

    void GetInputs()
    {
        if (webSocket)
        {
            moveInput = WebSocketInput.Instance.moveInput;
            steerInput = WebSocketInput.Instance.steerInput;
        }
        else
        {
            moveInput = Input.GetAxis("Vertical");
            steerInput = Input.GetAxis("Horizontal");
        }
        Debug.Log("move: " + moveInput);
        Debug.Log("steer: " + steerInput);
    }

    void Move()
    {
        bool braking = WebSocketInput.Instance != null &&
                       WebSocketInput.Instance.brake;

        currentSpeedKmh = carRb.linearVelocity.magnitude * 3.6f;

        foreach (var wheel in wheels)
        {
            if (currentSpeedKmh < maxSpeedKmh || moveInput < 0f)
            {
                wheel.wheelCollider.motorTorque =
                    moveInput * 600 * maxAcceleration * Time.deltaTime;
            } else
            {
                wheel.wheelCollider.motorTorque = 0f;
            }
        }
    }

    void Steer()
    {
        if (steerInput > 0) // turning right
        {
            wheels[0].wheelCollider.steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2))) * steerInput * turnSensitivity;
            wheels[1].wheelCollider.steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2))) * steerInput * turnSensitivity;
        }
        else if (steerInput < 0) // turning left
        {
            wheels[0].wheelCollider.steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius - (1.5f / 2))) * steerInput * turnSensitivity;
            wheels[1].wheelCollider.steerAngle = Mathf.Rad2Deg * Mathf.Atan(2.55f / (radius + (1.5f / 2))) * steerInput * turnSensitivity;
        }
        else
        {
            wheels[0].wheelCollider.steerAngle = 0f;
            wheels[1].wheelCollider.steerAngle = 0f;
        }
    }

    void addDownForce()
    {
        carRb.AddForce(-transform.up * downForce * carRb.linearVelocity.magnitude);
    }

    void Brake()
    {
        bool braking = WebSocketInput.Instance != null &&
                       WebSocketInput.Instance.brake;

        foreach (var wheel in wheels)
        {
            wheel.wheelCollider.brakeTorque =
                braking ? brakeAcceleration : 0f;
        }
    }

    void AnimatedWheels()
    {
        foreach (var wheel in wheels)
        {
            Quaternion rot;
            Vector3 pos;
            wheel.wheelCollider.GetWorldPose(out pos, out rot);
            wheel.wheelModel.transform.position = pos;
            wheel.wheelModel.transform.rotation = rot;
        }
    }
}
