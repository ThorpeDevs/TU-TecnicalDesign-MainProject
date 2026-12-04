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
    private bool _finishedLine = false;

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
    
    public void DoDialogue(string[] bodyText, string[] headerText)
    {
        if (_active) {return;}
        _active = true;
        
        // Error Logging
        if (bodyText != null && headerText != null)
        {
            Debug.Log("Dialogue Accepted, Starting Loop");
        }
        else {Debug.Log("Dialogue Error, Body Or Header Text Is Null");}
        
        //Activate UI
        uiParent.SetActive(true);
        
        // Loop to Start dialogue
        for (int i = 0; i < bodyText.Length; i++)
        {
            StartCoroutine(PrintDialouge(bodyText[i], headerText[i]));
            
        }
    }

    IEnumerator PrintDialouge(string currentText, string currentHeader)
    {
        // Show UI
        headerText.text = currentHeader;
        bodyText.text = "";
        
        Debug.Log(currentText);
        
        // Loop for Text Animation
        for (int c = 0; c < currentText.ToCharArray().Length; c++)
        {
            bodyText.text = bodyText.text + currentText.ToCharArray()[c];
            yield return new WaitForSeconds(0.05f);
        }
        // Temp
        yield return new WaitForSeconds(3f);
    }
}
