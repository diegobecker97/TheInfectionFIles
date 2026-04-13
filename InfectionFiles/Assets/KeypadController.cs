using UnityEngine;
using System.Collections;

public class KeypadController : MonoBehaviour
{
    public string code = "1234";//default code 1234, change this to what you want the code to be
    private string inputtedCode = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (code.Length != 4)
        {
            throw new System.Exception("Keypad code must be 4 digits");
        }
        if (!int.TryParse(code, out int intCode))
        {
            throw new System.Exception("Keypad code must be a valid integer");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (inputtedCode == code)
        {
            //code to unlock door goes here
        }
    }
}
