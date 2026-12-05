using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [Header("Dialogue Options")]
    [SerializeField] private bool waitForInput;
    [Header("Dialogue Text")]
    [SerializeField] private string[] headerText;
    [SerializeField] private string[] bodyText;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Detected");
        
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Entered");
            DialogueHandler.Instance.DoDialogue(bodyText, headerText, waitForInput);
        }
        else {Debug.Log("NOT Player");}
    }
}
