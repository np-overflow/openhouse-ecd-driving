using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarLights : MonoBehaviour
{

    public GameObject carLights;

    public void turnOnLights()
    {
        carLights.SetActive(true);
    }

    public void turnOffLights()
    {
        carLights.SetActive(false);
    }
}
