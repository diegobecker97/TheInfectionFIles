using UnityEngine;
using UnityEngine.Events;

public class ButtonBasement : MonoBehaviour
{
    public GameObject button;
    public UnityEvent onPress;
    public UnityEvent onRelease;
    GameObject presser;
    AudioSource sound;
    
    bool isPressed;

    Vector3 startPosition;

    bool hasBeenPressed;
    

    void Start()
    {
        sound = GetComponent<AudioSource>();
        isPressed = false;   
        startPosition = button.transform.localPosition;
        hasBeenPressed = false;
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
            hasBeenPressed = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject == presser)
        {
                button.transform.localPosition = startPosition;
                if (!hasBeenPressed)
            {
                onRelease.Invoke();
                isPressed = false;   
            }
        }
    }
}
    
