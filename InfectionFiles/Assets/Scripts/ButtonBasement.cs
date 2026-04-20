using UnityEngine;
using UnityEngine.Events;

public class ButtonBasement : MonoBehaviour
{
    public GameObject button;
    public UnityEvent onPress;
    public UnityEvent onRelease;
    GameObject presser;
    AudioSource sound;
    public AudioSource friendSound;
    bool isPressed;

    Vector3 startPosition;
    public bool isGoodButton;
    

    void Start()
    {
        sound = GetComponent<AudioSource>();
        isPressed = false;   
        startPosition = button.transform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isPressed)
        {
            button.transform.localPosition = new Vector3(0, 1f, 0);
            presser = other.gameObject;
            onPress.Invoke();
            sound.Play();
            isPressed = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == presser)
        {
            button.transform.localPosition = startPosition;
            onRelease.Invoke();
            isPressed = false;
        }
    }

    public void triggerEnd()
    {
        if (isGoodButton)
        {
            
        Debug.Log("you won");
        }
        else
        {
            Debug.Log("You died bro");
            friendSound.Play();
        }
    }
}
    
