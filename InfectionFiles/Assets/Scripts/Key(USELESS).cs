using UnityEngine;

public class Key : MonoBehaviour
{
    //private IXRSelectInteractable item;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ItemAdded()
    {
        Debug.Log("yay lois");
    }

    // Update is called once per frame
    void ItemRemoved()
    {
        Debug.Log("123123");
    }
}
