using UnityEngine;

public class DoorController : MonoBehaviour
{
    Vector3 pos;
    Vector3 rot;
    bool bLocked = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = transform.position;
        rot = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        if (bLocked)
        {
            transform.position = pos;
            transform.eulerAngles = rot;
        }
    }

    public void UnlockDoor()
    {
        bLocked = false;
    }
}
