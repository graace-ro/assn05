using System;
using UnityEngine;

public class collapse : MonoBehaviour
{
    float collapseSpeed = 0.1F;
    Boolean on;
    double minimumScale = 0;
    float maximumScale;
    float interpValue;
    double currentScale;
    double initialXScale;
    double initialZScale;
    double bladeLocalX;
    double bladeLocalZ;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialXScale = transform.localScale.x;
        initialZScale = transform.localScale.z;
        maximumScale = transform.localScale.y;
        currentScale = maximumScale;
        interpValue = maximumScale / collapseSpeed;
        on = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            interpValue = on ? -Mathf.Abs(interpValue) : Mathf.Abs(interpValue);
        }
    }
}
