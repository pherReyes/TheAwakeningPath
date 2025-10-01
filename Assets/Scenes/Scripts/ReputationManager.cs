using UnityEngine;
using UnityEngine.UI;

public class ReputationManager : MonoBehaviour
{
    public Text dialogueText;
    public static int playerReputation = 0;

    // Quest variables
    private bool swordQuestGiven = false;
    private bool swordQuestCompleted = false;

    void OnMouseDown()
    {
        if (dialogueText != null)
        {
            // CHECK REPUTATION FIRST
            if (playerReputation <= -10)
            {
                dialogueText.text = "Merchant: 'Thief! Get away from my shop!'";
            }
            // CHECK IF QUEST IS COMPLETE
            else if (swordQuestCompleted)
            {
                dialogueText.text = "Merchant: 'Thanks for the sword, hero! 50% off for you!'";
            }
            // CHECK IF PLAYER HAS SWORD FOR QUEST
            else if (swordQuestGiven && InventoryManager.instance.HasItem("Iron Sword"))
            {
                dialogueText.text = "Merchant: 'You brought the sword! Here's 50 gold!'";
                swordQuestCompleted = true;
                // Optional: Remove sword from inventory
                // InventoryManager.instance.RemoveItem("Iron Sword");
            }
            // GIVE QUEST IF NOT GIVEN YET
            else if (!swordQuestGiven)
            {
                dialogueText.text = "Merchant: 'Bring me a sword and I'll reward you!'";
                swordQuestGiven = true;
            }
            // DEFAULT DIALOGUE
            else
            {
                dialogueText.text = "Merchant: 'Hello, traveler. Still waiting for that sword...'";
            }
        }
    }
}