using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class KeypadController : MonoBehaviour
{
    public string code = "1234";//default code 1234, change this to what you want the code to be
    private string inputtedCode = "";
    public TextMeshPro keyPadCodeText;
    private bool solved = false;
    public GameObject Door;
    void Start()
    {
        inputtedCode = string.Empty;
        keyPadCodeText.text = "";
        if (code.Length != 4)
        {
            throw new System.Exception("Keypad code must be 4 digits");
        }
        if (!int.TryParse(code, out int intCode))
        {
            throw new System.Exception("Keypad code must be a valid integer");
        }
    }
    private bool checkCode()
    {
        if (inputtedCode.Equals(code))
        {
            Debug.Log("Correct code!");
            return true;
        }
        else
        {
            Debug.Log("Wrong code!");
            return false;
        }
    }
    private void KeyHandle(int num)
    {
        inputtedCode = inputtedCode + num;
        keyPadCodeText.text = inputtedCode;
        if (inputtedCode.Length == 4)
        {
            if (checkCode())
            {
                keyPadCodeText.color = Color.green;
                solved = true;
                //open door here
                if (Door != null)
                {
                    Door.SetActive(false);
                }
            }
            else
            {
                inputtedCode = "";
                keyPadCodeText.text = inputtedCode;
            }
        }
    }
    public void KeyPressed(int num)
    {
        if (!solved)
        {
            KeyHandle(num);
        }
    }
}
