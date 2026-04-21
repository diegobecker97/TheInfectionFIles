using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class ExitDoor : MonoBehaviour
{
    public AudioSource friendSound;
    public GameObject door;
    public bool canLeave = false;
    public void TriggerEnd()
    {
        Debug.Log("you won");
        friendSound.Play();
        Destroy(door);
        canLeave = true;
    }

    private void OnTriggerEnter(Collider col)
    {
        //not working currently
        if (col.tag == "Player" && canLeave)
        {
            Debug.Log("you left"); 

        }
    }
}
