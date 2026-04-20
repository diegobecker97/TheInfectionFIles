using UnityEngine;

public class GoodButton : MonoBehaviour
{
    public AudioSource friendSound;
    public GameObject door;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void TriggerEnd()
    {
        Debug.Log("you won");
        friendSound.Play();
        Destroy(door);
    }
}
