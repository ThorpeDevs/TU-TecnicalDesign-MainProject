using System;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueOptions[] dialogueOptions;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Detected");
        
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Entered");
            DialogueHandler.Instance.DoDialogue(dialogueOptions);
        }
        else {Debug.Log("NOT Player");}
    }
}

[System.Serializable]
public struct DialogueOptions
{
    public string headerText;
    public string bodyText;
    public bool ignoreInput;
    [Range(0.5f, 5f)]
    public float waitTime;
}
