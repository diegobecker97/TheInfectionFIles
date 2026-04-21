using System;
using UnityEngine;

public class LightController : MonoBehaviour
{
    public Light light;
    float timer;
    float flickerTimerMax;
    bool bFlicker = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        flickerTimerMax = UnityEngine.Random.Range(0.1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        if (bFlicker)
        {
            timer += Time.deltaTime;
            if (timer > flickerTimerMax)
            {
                if (light.enabled)
                {
                    light.enabled = false;
                    flickerTimerMax = UnityEngine.Random.Range(0.1f, 1f);
                }
                else
                {
                    light.enabled = true;
                    flickerTimerMax = 0.1f; ;
                }
                timer = 0;
            }
        }
        
    }

    public void BulbPlacedInSocket(int i)
    {
        light.color = Color.magenta;
        light.enabled = true;
        light.intensity = 10.0f;
        light.range = 20.0f;
        bFlicker = false;
    }
}
