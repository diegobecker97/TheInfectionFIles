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

    public GameObject winUI;
    public GameObject loseUI;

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
            StartCoroutine(LoadAfterSound(goodFriendSound, winUI));
        }
    }

    public void TriggerFail()
    {
        Debug.Log("you failed");
        badFriendSound.Play();
        StartCoroutine(LoadAfterSound(badFriendSound, loseUI));
    }

    IEnumerator LoadAfterSound(AudioSource audio, GameObject ui)
    {
        yield return new WaitWhile(() => audio.isPlaying);
        ui.SetActive(true);
        yield return new WaitForSeconds(4f); // 4 second to read ui

        SceneManager.LoadScene("MainMenu");
    }
}

