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
        for (int i = 0; i < bodyText.Length; i++)
        {
            PrintDialouge(bodyText[i], headerText[i]);
        }
    }

    IEnumerator PrintDialouge(string currentText, string currentHeader)
    {
        headerText.text = currentHeader;
        bodyText.text = "";
        
        for (int i = 0; i < currentText.ToCharArray().Length; i++)
        {
            bodyText.text = bodyText.text + currentText.ToCharArray()[i];
            yield return new WaitForSeconds(0.05f);
        }
    }
}
