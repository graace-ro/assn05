using System;
using UnityEngine;

public class collapse : MonoBehaviour
{
    float collapseSpeed = .1F;
    Boolean on;
    float minimumScale = 0f;
    float maximumScale;
    float interpValue;
    float currentScale;
    float initialXScale;
    float initialZScale;
    float bladeLocalX;
    float bladeLocalZ;
    public GameObject blade;

    [SerializeField] private AudioClip saberSound;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialXScale = transform.localScale.x;
        initialZScale = transform.localScale.z;
        maximumScale = transform.localScale.y;
        currentScale = maximumScale;
        bladeLocalX = initialXScale;
        bladeLocalZ = initialZScale;
        interpValue = maximumScale / collapseSpeed;
        on = true;
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PerformAction();
        }

        float oldScale = currentScale;

        currentScale += interpValue * Time.deltaTime;
        currentScale = Mathf.Clamp(currentScale, minimumScale, maximumScale);
        transform.localScale = new Vector3(bladeLocalX, currentScale, bladeLocalZ);

        if (on && !blade.activeSelf)
        {
            blade.SetActive(true);
        }
        else if(!on && blade.activeSelf && currentScale<=minimumScale)
        {
            blade.SetActive(false);
        }

        
    }

    void PerformAction()
    {
        on = !on;
        interpValue = on ? Mathf.Abs(interpValue) : -Mathf.Abs(interpValue);

        if (saberSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(saberSound);
        }
    }
}
