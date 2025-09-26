using UnityEngine;
using UnityEngine.UI;

public class ReputationManager : MonoBehaviour
{
    public Text dialogueText;
    public static int playerReputation = 0; // 0 = Neutral

    void OnMouseDown()
    {
        if (dialogueText != null)
        {
            if (playerReputation >= 10)
            {
                dialogueText.text = "Merchant: 'Hero! Everything is 50% off for you!'";
            }
            else if (playerReputation <= -10)
            {
                dialogueText.text = "Merchant: 'Thief! Get away from my shop!'";
            }
            else
            {
                dialogueText.text = "Merchant: 'Hello, traveler.'";
            }
        }
    }
}