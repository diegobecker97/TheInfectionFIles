using UnityEngine;

public class Radio : MonoBehaviour
{
    public AudioSource audioSource;
    
    public void OnInteract()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
        else
            audioSource.Play();
    }
}
