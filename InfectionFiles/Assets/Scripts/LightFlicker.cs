using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    public Light light;
    float timer;
    float flickerTimerMax;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        flickerTimerMax = UnityEngine.Random.Range(0.1f, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > flickerTimerMax)
        {
            if (light.enabled)
            {
                light.enabled = false;
                flickerTimerMax = 0.1f;
            }
            else
            {
                light.enabled = true;
                flickerTimerMax = UnityEngine.Random.Range(1f, 10f);
            }
            timer = 0;
        }
    }
}
