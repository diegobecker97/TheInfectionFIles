using UnityEngine;

public class LightController : MonoBehaviour
{
    public Light light;
    float timer;
    float flickerTimerMax;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        flickerTimerMax = Random.Range(0.1f, 1f);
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
                flickerTimerMax = Random.Range(0.1f, 1f);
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
