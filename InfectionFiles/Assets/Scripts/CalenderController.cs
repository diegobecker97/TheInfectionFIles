using TMPro;
using UnityEngine;

public class CalenderController : MonoBehaviour
{
    public TextMeshPro codeText;
    public string code = "1121";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (codeText)
        {
            codeText.text = string.Empty;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < 6.5 && transform.position.x > -6.5 && transform.position.y < 6.5 && transform.position.y > -6.5)
        {
            codeText.text = code;
        }
        else
        {
            codeText.text = "";
        }
    }
}
