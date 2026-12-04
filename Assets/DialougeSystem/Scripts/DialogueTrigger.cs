using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private string[] headerText;
    [SerializeField] private string[] bodyText;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Detected");
        
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Entered");
            DialogueHandler.Instance.DoDialogue(bodyText, headerText);
        }
        else {Debug.Log("NOT Player");}
    }
}
