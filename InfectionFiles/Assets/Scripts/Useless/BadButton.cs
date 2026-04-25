using UnityEngine;

public class BadButton : MonoBehaviour
{
    public AudioSource friendSound;
    
    public void TriggerEnd()
    {
        Debug.Log("you failed");
        friendSound.Play();
    }
}
