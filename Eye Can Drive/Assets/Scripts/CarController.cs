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
    public bool manualStop = false;

    public float maxAcceleration = 30.0f;
    public float maxSpeedKmh = 170f;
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

    private Vector3 teleportPosition = new Vector3(-261.375f, 52.52f, 80.81799f);
    private Quaternion teleportRotation = Quaternion.Euler(0f, 19.267f, 0f);
    
    void Start()
    {
        carRb = GetComponent<Rigidbody>();
        carRb.centerOfMass = _centerOfMass;
        carRb.angularDamping = 1f;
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
        addDownForce();
        Teleport();
        StabilityControl();
    }

    void GetInputs()
    {
        if (manualStop)
        {
            moveInput = 0f;
            steerInput = 0f;
        } 
        else if (webSocket)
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
        float speed = carRb.linearVelocity.magnitude;
        carRb.AddForce(-transform.up * downForce * speed * speed);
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

    void Teleport()
    {
        if (transform.position.y < 0f)
        {
            transform.SetPositionAndRotation(teleportPosition, teleportRotation);

            if (carRb != null)
            {
                carRb.linearVelocity = Vector3.zero;
                carRb.angularVelocity = Vector3.zero;
            }
        }
    }

    void StabilityControl()
    {
        Vector3 localVel = transform.InverseTransformDirection(carRb.linearVelocity);
        float yawRate = carRb.angularVelocity.y;

        // If sliding sideways, counter yaw
        float correction = Mathf.Clamp(-yawRate * Mathf.Abs(localVel.z), -1f, 1f);

        carRb.AddTorque(Vector3.up * correction * 500f);
    }

}
