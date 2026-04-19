using UnityEngine;

public class StartAudio : MonoBehaviour
{
    public AudioSource first;
    public AudioSource second;

    private bool hasPlayedSecond = false;

    void Start()
    {
        first.Play();
    }

    void Update()
    {
        if (!first.isPlaying && !hasPlayedSecond)
        {
            second.Play();
            hasPlayedSecond = true;
        }
    }
}

