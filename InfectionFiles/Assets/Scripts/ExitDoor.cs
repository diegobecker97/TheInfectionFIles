using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.SceneManagement;
using System.Collections;

public class ExitDoor : MonoBehaviour
{
    public AudioSource goodFriendSound;
    public AudioSource badFriendSound;
    public GameObject door;
    bool canLeave = false;
    bool isLeaving = false;
    public void TriggerWin()
    {
        Debug.Log("you won");
        goodFriendSound.Play();
        Destroy(door);
        canLeave = true;
    }

    private void OnTriggerEnter(Collider col)
    {
        //not working currently
        if (col.transform.root.CompareTag("Player") && canLeave && !isLeaving)
        {
            isLeaving = true;
            Debug.Log("you left"); 
            StartCoroutine(LoadAfterSound(goodFriendSound));
        }
    }

    public void TriggerFail()
    {
        Debug.Log("you failed");
        badFriendSound.Play();
        StartCoroutine(LoadAfterSound(badFriendSound));
    }

    IEnumerator LoadAfterSound(AudioSource audio)
    {
        yield return new WaitWhile(() => audio.isPlaying);

        SceneManager.LoadScene("MainMenu");
    }
}

