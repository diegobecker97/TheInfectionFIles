using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class KeypadController : MonoBehaviour
{
    public string code = "1234";//default code 1234, change this to what you want the code to be
    private string inputtedCode = "12";
    private Transform ScreenBase;
    private TMP_Text keyPadCodeText;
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
        
        ScreenBase = transform.Find("ScreenBase");
        if (ScreenBase != null)
        {
            keyPadCodeText = ScreenBase.GetChild(1).GetComponent<TMP_Text>();
            keyPadCodeText.text = inputtedCode;
        }

        
    }

    // Update is called once per frame
    void Update()
    {
        //keyPadCodeText.text = inputtedCode;
        keyPadCodeText.text = inputtedCode;
        Debug.Log(inputtedCode);
        if (inputtedCode == code)
        {
            //code to unlock door goes here
        }
    }
    private void KeyHandle(int num)
    {
        inputtedCode = inputtedCode + num;
    }
    public void KeyPressed(int num)
    {
        KeyHandle(num);
        //inputtedCode = inputtedCode + num;
        //if (keyPadCodeText != null)
        //{

        //}
        Debug.Log("Key " + num + " pressed");
    }
}
