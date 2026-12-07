using System;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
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

    private void Update()
    {
        Mouse mouse = Mouse.current;
        
        _leftClicked = mouse.leftButton.isPressed;
    }

    public void DoDialogue(DialogueOptions[]  dialogueOptions)
    {
        if (_active) {return;}
        _active = true;
        
        // Show UI
        uiParent.SetActive(true);
        
        //Activate UI
        StartCoroutine(PrintDialouge(dialogueOptions));
    }

    IEnumerator PrintDialouge(DialogueOptions[] dialogueOptions)
    {
        
        for (int i = 0; i < dialogueOptions.Length; i++)
        {
            // Error Checking
            if (dialogueOptions[i].bodyText != null && dialogueOptions[i].headerText != null) { Debug.Log("Dialogue Accepted, Starting Loop");}
            else {Debug.Log("Dialogue Error, Body Or Header Text Is Null");}
            
            // Adjust UI
            headerText.text = dialogueOptions[i].headerText;
            bodyText.text = "";
        
            // Loop for Text Animation
            for (int c = 0; c < dialogueOptions[i].bodyText.ToCharArray().Length; c++)
            {
                bodyText.text = bodyText.text + dialogueOptions[i].bodyText.ToCharArray()[c];
                yield return new WaitForSeconds(0.05f);
            }

            if (!dialogueOptions[i].ignoreInput)
            {
                // Loops Untill Left Click
                yield return new WaitUntil(() => _leftClicked);
                // Stops Click (incase of short dialogue so it doesnt skip)
                _leftClicked = false;
            }
            else { yield return new WaitForSeconds(dialogueOptions[i].waitTime); }
        }
        
        // Hide UI
        uiParent.SetActive(false);
        _active = false;
    }
}
