using UnityEngine;
using UnityEngine.UI;

public class SimpleNPC : MonoBehaviour
{
    public Text dialogueText;
    private int conversationState = 0;
    private bool questGiven = false;
    private bool questCompleted = false;

    void OnMouseDown()
    {
        if (dialogueText != null)
        {
            if (!questGiven)
            {
                dialogueText.text = "Merchant: 'Bring me a sword and I'll reward you!'";
                questGiven = true;
            }
            else if (!questCompleted && InventoryManager.instance.HasItem("Iron Sword"))
            {
                dialogueText.text = "Merchant: 'You brought the sword! Here's 50 gold!'";
                questCompleted = true;
                // Remove sword from inventory (optional)
                // Give gold reward (we'll implement currency later)
            }
            else if (questCompleted)
            {
                dialogueText.text = "Merchant: 'Thanks for the sword, hero!'";
            }
            else
            {
                dialogueText.text = "Merchant: 'Still waiting for that sword...'";
            }
        }
    }
}