using System;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

public class DialogueHandler : MonoBehaviour
{
    // Dialogue UI
    [Header("UI References")]
    [SerializeField] private GameObject uiParent;
    [SerializeField] private TMP_Text headerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private GameObject optionParent;
    [SerializeField] private TMP_Text optionAText;
    [SerializeField] private TMP_Text optionBText;
    
    // Hidden Variables
    private bool _isOptionA = false;
    private bool _isOptionB = false;
    
    private bool _active = false;
    private bool _leftClicked = false;

    public static DialogueHandler Instance;

    private void Awake()
    {
        // Instance Null Check
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        
        optionParent.SetActive(false);
        uiParent.SetActive(false);
    }
    
    public void OnOptionA()
    {
        _isOptionA = true;
    }

    public void OnOptionB()
    {
        _isOptionB = true;
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _leftClicked = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            _leftClicked = false;
        }
    }

    public void DoDialogue(string[] _bodyText, string[] _headerText, bool waitForInput)
    {
        if (_active) {return;}
        _active = true;
        
        // Show UI
        uiParent.SetActive(true);
        
        //Activate UI
        StartCoroutine(PrintDialouge(_bodyText, _headerText, waitForInput));
    }

    IEnumerator PrintDialouge(string[] currentText, string[] currentHeader,  bool waitForInput)
    {
        
        for (int i = 0; i < currentHeader.Length; i++)
        {
            // Error Checking
            if (currentText[i] != null && currentHeader[i] != null) { Debug.Log("Dialogue Accepted, Starting Loop");}
            else {Debug.Log("Dialogue Error, Body Or Header Text Is Null");}
            
            // Adjust UI
            headerText.text = currentHeader[i];
            bodyText.text = "";
            //Debug.Log(currentText[i]);
        
            // Loop for Text Animation
            for (int c = 0; c < currentText[i].ToCharArray().Length; c++)
            {
                bodyText.text = bodyText.text + currentText[i].ToCharArray()[c];
                yield return new WaitForSeconds(0.05f);
            }

            if (waitForInput)
            {
                // Loops Untill Left Click
                while (!_leftClicked) { yield return null; }
                // Stops Click (incase of short dialogue so it doesnt skip)
                _leftClicked = false;
            }
            else { yield return new WaitForSeconds(3f); }
        }
        
        // Hide UI
        uiParent.SetActive(false);
    }
}
